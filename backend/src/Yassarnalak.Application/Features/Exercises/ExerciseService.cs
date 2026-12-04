using Microsoft.EntityFrameworkCore;
using Yassarnalak.Application.Features.Exercises.DTOs;
using Yassarnalak.Application.Interfaces;
using Yassarnalak.Domain.Entities;
using Yassarnalak.Domain.Exceptions;

namespace Yassarnalak.Application.Features.Exercises;

public class ExerciseService : IExerciseService
{
    private readonly IApplicationDbContext _db;

    public ExerciseService(IApplicationDbContext db)
    {
        _db = db;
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
}
