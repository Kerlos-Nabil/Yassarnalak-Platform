using Yassarnalak.Application.Features.Exercises.DTOs;
using Yassarnalak.Domain.Enums;

namespace Yassarnalak.Application.Features.Assignments.DTOs;

public class ChildAssignmentDto
{
    public Guid AssignmentId { get; set; }

    public Guid ExerciseId { get; set; }

    public string Title { get; set; } = null!;

    public string? SkillArea { get; set; }

    public SkillLevel? Level { get; set; }

    public int QuestionCount { get; set; }

    public AssignmentStatus Status { get; set; }

    public DateTimeOffset AssignedAt { get; set; }

    public DateTimeOffset? CompletedAt { get; set; }

    public bool? IsCorrect { get; set; }
}

public class ChildAssignmentDetailDto
{
    public Guid AssignmentId { get; set; }

    public Guid ExerciseId { get; set; }

    public string ChildId { get; set; } = null!;

    public string Title { get; set; } = null!;

    public string? SkillArea { get; set; }

    public SkillLevel? Level { get; set; }

    public AssignmentStatus Status { get; set; }

    public DateTimeOffset AssignedAt { get; set; }

    public DateTimeOffset? CompletedAt { get; set; }

    public string? AudioText { get; set; }

    public List<ExerciseQuestionDto> Questions { get; set; } = new();
}
