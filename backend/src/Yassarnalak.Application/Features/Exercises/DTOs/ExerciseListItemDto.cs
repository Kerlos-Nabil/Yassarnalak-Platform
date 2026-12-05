using Yassarnalak.Domain.Enums;

namespace Yassarnalak.Application.Features.Exercises.DTOs;

public class ExerciseListItemDto
{
    public Guid Id { get; set; }

    public string Title { get; set; } = null!;

    public string TemplateId { get; set; } = null!;

    public string? SkillArea { get; set; }

    public SkillLevel? Level { get; set; }

    public ExerciseStatus Status { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }
}
