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
    private const string AudioFolder = "exercise-audio";

    private readonly IExerciseRepository _exercises;
    private readonly IExerciseTemplateRepository _templates;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IFileStorageService _storage;
    private readonly ILogger<ExerciseService> _logger;

    public ExerciseService(
        IExerciseRepository exercises,
        IExerciseTemplateRepository templates,
        IUnitOfWork unitOfWork,
        IFileStorageService storage,
        ILogger<ExerciseService> logger)
    {
        _exercises = exercises;
        _templates = templates;
        _unitOfWork = unitOfWork;
        _storage = storage;
        _logger = logger;
    }

    public async Task<ExerciseDto> CreateDraftAsync(
        string specialistId,
        CreateExerciseDto dto,
        CancellationToken ct = default)
    {
        var template = await _templates.GetByIdReadOnlyAsync(dto.TemplateId, ct)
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

        _exercises.Add(exercise);
        await _unitOfWork.SaveChangesAsync(ct);

        return exercise.ToDto();
    }

    public async Task<PagedResult<ExerciseListItemDto>> ListMineAsync(
        string specialistId,
        ExerciseListQuery query,
        CancellationToken ct = default)
    {
        var (page, pageSize) = PaginationDefaults.Normalize(query.Page, query.PageSize);

        var (items, totalCount) = await _exercises.ListMineAsync(specialistId, query, page, pageSize, ct);

        return PagedResult<ExerciseListItemDto>.Create(items, page, pageSize, totalCount);
    }

    // #40
    public async Task<ExerciseDto> GetByIdAsync(
        string specialistId,
        Guid id,
        CancellationToken ct = default)
    {
        var exercise = await _exercises.GetOwnedAsync(specialistId, id, asNoTracking: true, cancellationToken: ct)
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
        var exercise = await _exercises.GetOwnedAsync(specialistId, id, cancellationToken: ct)
            ?? throw ExerciseNotFound();

        if (!string.Equals(dto.TemplateId, exercise.TemplateId, StringComparison.Ordinal))
        {
            throw new DomainValidationException(
                "The template of an existing exercise cannot be changed. Create a new exercise instead.");
        }

        var template = await _templates.GetByIdReadOnlyAsync(exercise.TemplateId, ct)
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

        await _unitOfWork.SaveChangesAsync(ct);

        return exercise.ToDto();
    }

    // #42
    public async Task<ExercisePreviewDto> GetPreviewAsync(
        string specialistId,
        Guid id,
        CancellationToken ct = default)
    {
        var exercise = await _exercises.GetOwnedAsync(
                specialistId, id, asNoTracking: true, includeTemplate: true, cancellationToken: ct)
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
        var exercise = await _exercises.GetOwnedAsync(specialistId, id, cancellationToken: ct)
            ?? throw ExerciseNotFound();

        if (exercise.Status == ExerciseStatus.Published)
        {
            return exercise.ToDto();
        }

        var template = await _templates.GetByIdReadOnlyAsync(exercise.TemplateId, ct)
            ?? throw new NotFoundException($"Template '{exercise.TemplateId}' was not found.");

        exercise.EnsureCanPublish(template);

        await ResolveAudioAsync(dto.AudioSource!.Value, exercise, ct);

        exercise.MarkPublished();
        await _unitOfWork.SaveChangesAsync(ct);

        return exercise.ToDto();
    }

    // #44
    public async Task<AudioUploadResultDto> UploadAudioAsync(
        string specialistId,
        Guid id,
        AudioUploadDto upload,
        CancellationToken ct = default)
    {
        var exercise = await _exercises.GetOwnedAsync(specialistId, id, cancellationToken: ct)
            ?? throw ExerciseNotFound();

        exercise.EnsureEditable();

        if (upload?.Content is null)
        {
            throw new DomainValidationException("Audio file content is required.");
        }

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
        var source = await _exercises.GetOwnedAsync(specialistId, id, asNoTracking: true, cancellationToken: ct)
            ?? throw ExerciseNotFound();

        var copy = source.DuplicateAsDraft();

        _exercises.Add(copy);
        await _unitOfWork.SaveChangesAsync(ct);

        return copy.ToDto();
    }

    // #46
    public async Task<ExerciseDto> ArchiveAsync(
        string specialistId,
        Guid id,
        CancellationToken ct = default)
    {
        var exercise = await _exercises.GetOwnedAsync(specialistId, id, cancellationToken: ct)
            ?? throw ExerciseNotFound();

        exercise.Archive();
        await _unitOfWork.SaveChangesAsync(ct);

        return exercise.ToDto();
    }

    public async Task DeleteAsync(
        string specialistId,
        Guid id,
        CancellationToken ct = default)
    {
        var exercise = await _exercises.GetOwnedAsync(specialistId, id, cancellationToken: ct)
            ?? throw ExerciseNotFound();

        await _exercises.RemoveAsync(exercise, ct);
        await _unitOfWork.SaveChangesAsync(ct);
    }

    private static NotFoundException ExerciseNotFound() =>
        new("Exercise not found.");

    private async Task SaveAndDeleteReplacedFileAsync(
        string newFileId,
        string? replacedFileId,
        CancellationToken ct)
    {
        try
        {
            await _unitOfWork.SaveChangesAsync(ct);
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
