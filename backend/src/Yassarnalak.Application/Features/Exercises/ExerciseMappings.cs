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
}
