using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Yassarnalak.Application.Common.Models;
using Yassarnalak.Application.Features.Exercises.DTOs;
using Yassarnalak.Application.Interfaces;
using Yassarnalak.Domain.Entities;
using Yassarnalak.Domain.Enums;
using Yassarnalak.Domain.Exceptions;

namespace Yassarnalak.Application.Features.Exercises;

public class ExerciseService : IExerciseService
{
    private const int DefaultPageSize = 12;
    private const int MaxPageSize = 50;
    private const string AudioFolder = "exercise-audio";

    private readonly IApplicationDbContext _db;
    private readonly IFileStorageService _storage;
    private readonly ILogger<ExerciseService> _logger;

    public ExerciseService(
        IApplicationDbContext db,
        IFileStorageService storage,
        ILogger<ExerciseService> logger)
    {
        _db = db;
        _storage = storage;
        _logger = logger;
    }

    public async Task<ExerciseDto> CreateDraftAsync(
        string specialistId,
        CreateExerciseDto dto,
        CancellationToken ct = default)
    {
        // A bad reference inside the body is a client mistake -> 400, not 404.
        var template = await _db.ExerciseTemplates
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == dto.TemplateId, ct)
            ?? throw new DomainValidationException(
                $"Template '{dto.TemplateId}' does not exist.");

        var exercise = Exercise.CreateDraft(
            specialistId,
            template.Id,
            dto.Title,
            dto.LearningDifficulty,
            dto.SkillArea ?? template.SkillArea,
            dto.Level,
            dto.Questions?.Select(q => q.ToEntity()),
            dto.AudioText,
            dto.PrivateNote);

        _db.Exercises.Add(exercise);
        await _db.SaveChangesAsync(ct);

        return exercise.ToDto();
    }

    public async Task<PagedResult<ExerciseListItemDto>> ListMineAsync(
        string specialistId,
        ExerciseListQuery query,
        CancellationToken ct = default)
    {
        // 1. Clamp paging before building the query.
        var page = Math.Max(query.Page, 1);
        var pageSize = query.PageSize <= 0
            ? DefaultPageSize
            : Math.Min(query.PageSize, MaxPageSize);

        // 2. Ownership is the security boundary: only my rows, always.
        var exercises = _db.Exercises
            .AsNoTracking()
            .Where(e => e.SpecialistId == specialistId);

        // 3. Archived exercises are hidden unless explicitly requested.
        exercises = query.Status.HasValue
            ? exercises.Where(e => e.Status == query.Status.Value)
            : exercises.Where(e => e.Status != ExerciseStatus.Archived);

        // 4. Optional filters. Each one is only added when the caller sent it.
        if (!string.IsNullOrWhiteSpace(query.SkillArea))
        {
            var skillArea = query.SkillArea.Trim();
            exercises = exercises.Where(e => e.SkillArea == skillArea);
        }

        if (query.Level.HasValue)
        {
            exercises = exercises.Where(e => e.Level == query.Level.Value);
        }

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim();
            exercises = exercises.Where(e => e.Title.Contains(term));
        }

        // 5. Count the whole filtered set before paging.
        var totalCount = await exercises.CountAsync(ct);

        // 6. Order before Skip/Take. Id is the stable tie-breaker.
        var items = await exercises
            .OrderByDescending(e => e.UpdatedAt)
            .ThenByDescending(e => e.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(e => new ExerciseListItemDto
            {
                Id = e.Id,
                Title = e.Title,
                TemplateId = e.TemplateId,
                SkillArea = e.SkillArea,
                Level = e.Level,
                Status = e.Status,
                UpdatedAt = e.UpdatedAt
            })
            .ToListAsync(ct);

        return new PagedResult<ExerciseListItemDto>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    // #40
    public async Task<ExerciseDto> GetByIdAsync(
        string specialistId,
        Guid id,
        CancellationToken ct = default)
    {
        var exercise = await Owned(specialistId, id)
            .AsNoTracking()
            .FirstOrDefaultAsync(ct)
            ?? throw ExerciseNotFound();

        return exercise.ToDto();
    }

    // #41
    public async Task<ExerciseDto> UpdateAsync(
        string specialistId,
        Guid id,
        UpdateExerciseDto dto,
        CancellationToken ct = default)
    {
        // Tracked (no AsNoTracking): we change it and call SaveChanges.
        var exercise = await Owned(specialistId, id).FirstOrDefaultAsync(ct)
            ?? throw ExerciseNotFound();

        if (!string.Equals(dto.TemplateId, exercise.TemplateId, StringComparison.Ordinal))
        {
            throw new DomainValidationException(
                "The template of an existing exercise cannot be changed. Create a new exercise instead.");
        }

        var template = await _db.ExerciseTemplates
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == exercise.TemplateId, ct)
            ?? throw new NotFoundException($"Template '{exercise.TemplateId}' was not found.");

        exercise.UpdateContent(
            dto.Title,
            dto.LearningDifficulty,
            dto.SkillArea ?? template.SkillArea,
            dto.Level,
            dto.Questions?.Select(q => q.ToEntity()),
            dto.AudioText,
            dto.PrivateNote,
            template);

        await _db.SaveChangesAsync(ct);

        return exercise.ToDto();
    }

    // #42
    public async Task<ExercisePreviewDto> GetPreviewAsync(
        string specialistId,
        Guid id,
        CancellationToken ct = default)
    {
        var exercise = await Owned(specialistId, id)
            .AsNoTracking()
            .Include(e => e.Template) // we need the template's layout key
            .FirstOrDefaultAsync(ct)
            ?? throw ExerciseNotFound();

        return exercise.ToPreviewDto();
    }

    // #43
    public async Task<ExerciseDto> PublishAsync(
        string specialistId,
        Guid id,
        PublishExerciseDto dto,
        CancellationToken ct = default)
    {
        var exercise = await Owned(specialistId, id).FirstOrDefaultAsync(ct)
            ?? throw ExerciseNotFound();

        // Publishing twice is a no-op (spec #43): nothing to validate, no second audio file.
        if (exercise.Status == ExerciseStatus.Published)
        {
            return exercise.ToDto();
        }

        var template = await _db.ExerciseTemplates
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == exercise.TemplateId, ct)
            ?? throw new NotFoundException($"Template '{exercise.TemplateId}' was not found.");

        // Step 1: strict checks (throws field-level errors, changes nothing).
        exercise.EnsureCanPublish(template);

        // Step 2: audio. If this throws, the exercise stays a draft because step 3 never runs.
        await ResolveAudioAsync(dto.AudioSource!.Value, exercise, ct);

        // Step 3: only now change the status.
        exercise.MarkPublished();
        await _db.SaveChangesAsync(ct);

        return exercise.ToDto();
    }

    // #44
    public async Task<AudioUploadResultDto> UploadAudioAsync(
        string specialistId,
        Guid id,
        AudioUploadDto upload,
        CancellationToken ct = default)
    {
        var exercise = await Owned(specialistId, id).FirstOrDefaultAsync(ct)
            ?? throw ExerciseNotFound();

        // Reject archived exercises BEFORE writing anything to storage.
        exercise.EnsureEditable();

        if (upload?.Content is null)
        {
            throw new DomainValidationException("Audio file content is required.");
        }

        // The request size is capped by the controller (6 MB), so buffering is safe.
        // Validating the real bytes is more reliable than trusting a declared length.
        using var buffer = new MemoryStream();
        await upload.Content.CopyToAsync(buffer, ct);

        AudioFileValidator.EnsureValid(upload.FileName, upload.ContentType, buffer);
        buffer.Position = 0;

        var newFileId = await _storage.SaveAsync(
            buffer,
            Path.GetFileName(upload.FileName),
            upload.ContentType!,
            AudioFolder,
            ct);

        var replacedFileId = exercise.AudioFileId;
        exercise.SetAudioFile(newFileId);

        await SaveAndDeleteReplacedFileAsync(newFileId, replacedFileId, ct);

        return new AudioUploadResultDto { AudioFileId = newFileId };
    }

    // #45
    public async Task<ExerciseDto> DuplicateAsync(
        string specialistId,
        Guid id,
        CancellationToken ct = default)
    {
        // AsNoTracking: we only read the source. The copy is a brand-new entity.
        var source = await Owned(specialistId, id)
            .AsNoTracking()
            .FirstOrDefaultAsync(ct)
            ?? throw ExerciseNotFound();

        var copy = source.DuplicateAsDraft();

        _db.Exercises.Add(copy);
        await _db.SaveChangesAsync(ct);

        return copy.ToDto();
    }

    // #46
    public async Task<ExerciseDto> ArchiveAsync(
        string specialistId,
        Guid id,
        CancellationToken ct = default)
    {
        var exercise = await Owned(specialistId, id).FirstOrDefaultAsync(ct)
            ?? throw ExerciseNotFound();

        exercise.Archive();
        await _db.SaveChangesAsync(ct);

        return exercise.ToDto();
    }

    // Ownership filter shared by every single-exercise endpoint (#40 to #46).
    // "Not mine" and "does not exist" are indistinguishable on purpose.
    private IQueryable<Exercise> Owned(string specialistId, Guid id) =>
        _db.Exercises.Where(e => e.Id == id && e.SpecialistId == specialistId);

    // One message for "missing" and "not yours". Two messages would leak which ids exist.
    private static NotFoundException ExerciseNotFound() =>
        new("Exercise not found.");

    // Files and the database cannot share a transaction. Order: save the database, then
    // delete the replaced file. If the save fails, delete the newly written file instead
    // so it never becomes an orphan.
    private async Task SaveAndDeleteReplacedFileAsync(
        string newFileId,
        string? replacedFileId,
        CancellationToken ct)
    {
        try
        {
            await _db.SaveChangesAsync(ct);
        }
        catch
        {
            await TryDeleteFileAsync(newFileId);
            throw;
        }

        if (replacedFileId is not null && replacedFileId != newFileId)
        {
            await TryDeleteFileAsync(replacedFileId);
        }
    }

    private async Task TryDeleteFileAsync(string fileId)
    {
        try
        {
            await _storage.DeleteAsync(fileId, CancellationToken.None);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not delete audio file {FileId}.", fileId);
        }
    }

    private static Task ResolveAudioAsync(
        AudioSource source,
        Exercise exercise,
        CancellationToken ct)
    {
        if (source == AudioSource.None)
        {
            return Task.CompletedTask;
        }

        if (source == AudioSource.Upload)
        {
            if (string.IsNullOrWhiteSpace(exercise.AudioFileId))
            {
                throw new DomainValidationException(
                    "Upload an audio file before publishing with audioSource 'upload'.");
            }

            return Task.CompletedTask;
        }

        throw new DomainValidationException(
            $"audioSource '{source.ToString().ToLowerInvariant()}' is not available yet. " +
            "Publish with 'none' or 'upload' until text-to-speech is configured.");
    }
}
