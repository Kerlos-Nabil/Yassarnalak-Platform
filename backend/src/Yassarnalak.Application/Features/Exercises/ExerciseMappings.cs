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
        Questions = exercise.Questions.Select(q => new ExerciseQuestionDto
        {
            Question = q.Question,
            CorrectOptionId = q.CorrectOptionId,
            Options = q.Options.Select(o => new ExerciseOptionDto
            {
                Id = o.Id,
                Text = o.Text
            }).ToList()
        }).ToList(),
        AudioText = exercise.AudioText,
        PrivateNote = exercise.PrivateNote,
        Status = exercise.Status,
        CreatedAt = exercise.CreatedAt,
        UpdatedAt = exercise.UpdatedAt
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
