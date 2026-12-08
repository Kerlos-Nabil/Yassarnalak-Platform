using Yassarnalak.Application.Features.Exercises.DTOs;
using Yassarnalak.Domain.Entities;

namespace Yassarnalak.Application.Features.Exercises;

internal static class ExerciseMappings
{
    public static ExerciseTemplateDto ToDto(this ExerciseTemplate template) => new()
    {
        Id = template.Id,
        Name = template.Name,
        SkillArea = template.SkillArea,
        Description = template.Description,
        LayoutKey = template.LayoutKey,
        Fields = template.Fields.Select(f => new TemplateFieldDto
        {
            Key = f.key,
            Label = f.Label,
            Required = f.Required,
            HelpText = f.HelpText,
            Min = f.Min,
            Max = f.Max
        }).ToList()
    };

    public static ExerciseDto ToDto(this Exercise exercise) => new()
    {
        Id = exercise.Id,
        TemplateId = exercise.TemplateId,
        Title = exercise.Title,
        LearningDifficulty = exercise.LearningDifficulty,
        SkillArea = exercise.SkillArea,
        Level = exercise.Level,
        Questions = exercise.Questions.Select(q => q.ToDto()).ToList(),
        AudioText = exercise.AudioText,
        AudioFileId = exercise.AudioFileId,
        PrivateNote = exercise.PrivateNote,
        Status = exercise.Status,
        CreatedAt = exercise.CreatedAt,
        UpdatedAt = exercise.UpdatedAt
    };

    /// <summary>
    /// #42. The child's view plus the correct answer for the specialist.
    /// The exercise.Template navigation property must be loaded (Include) before calling this.
    /// </summary>
    public static ExercisePreviewDto ToPreviewDto(this Exercise exercise) => new()
    {
        Id = exercise.Id,
        TemplateId = exercise.TemplateId,
        LayoutKey = exercise.Template.LayoutKey,
        Title = exercise.Title,
        SkillArea = exercise.SkillArea,
        Level = exercise.Level,
        Status = exercise.Status,
        Questions = exercise.Questions.Select(q => q.ToDto()).ToList(),
        // No audio infrastructure yet (Member 5, T5.2). Filled in Stage B.
        AudioUrl = null
    };

    public static ExerciseQuestionDto ToDto(this ExerciseQuestion question) => new()
    {
        Question = question.Question,
        CorrectOptionId = question.CorrectOptionId,
        Options = question.Options.Select(o => new ExerciseOptionDto
        {
            Id = o.Id,
            Text = o.Text
        }).ToList()
    };

    public static ExerciseQuestion ToEntity(this ExerciseQuestionDto dto) => new()
    {
        Question = dto.Question ?? string.Empty,
        CorrectOptionId = dto.CorrectOptionId,
        // A client can send "options": null even though the property is non-nullable.
        Options = dto.Options?
            .Select(o => new ExerciseOption
            {
                Id = o.Id,
                Text = o.Text ?? string.Empty
            })
            .ToList()
            ?? new List<ExerciseOption>()
    };
}
