using Yassarnalak.Domain.Enums;

namespace Yassarnalak.Application.Features.Assignments.DTOs;

public class ChildAssignmentDto
{
    public Guid AssignmentId { get; set; }

    public Guid ExerciseId { get; set; }

    public string Title { get; set; } = null!;

    public AssignmentStatus Status { get; set; }

    public DateTimeOffset AssignedAt { get; set; }

    public DateTimeOffset? CompletedAt { get; set; }

    /// <summary>
    /// Whether the child's answer was correct. Always null until Member 4's attempts exist
    /// (the child's submit flow, T4.2). The field is here so the contract does not change later.
    /// </summary>
    public bool? IsCorrect { get; set; }
}
