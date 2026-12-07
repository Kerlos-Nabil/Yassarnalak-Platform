using Yassarnalak.Domain.Enums;

namespace Yassarnalak.Application.Features.Exercises.DTOs;

public class ExerciseDto
{
    public Guid Id { get; set; }

    public string TemplateId { get; set; } = null!;

    public string Title { get; set; } = null!;

    public LearningDifficulty? LearningDifficulty { get; set; }

    public string? SkillArea { get; set; }

    public SkillLevel? Level { get; set; }

    public List<ExerciseQuestionDto> Questions { get; set; } = new();

    public string? AudioText { get; set; }

    public string? AudioFileId { get; set; }

    public string? PrivateNote { get; set; }

    public ExerciseStatus Status { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }
}
