using Yassarnalak.Domain.Enums;

namespace Yassarnalak.Application.Features.Assignments.DTOs;

public class SubmitAssignmentResultDto
{
    public Guid AssignmentId { get; set; }

    public string ChildId { get; set; } = null!;

    public AssignmentStatus Status { get; set; }

    public DateTimeOffset? CompletedAt { get; set; }

    public int PointsAwarded { get; set; }

    public int TotalPoints { get; set; }

    public int CurrentStreak { get; set; }

    public int LongestStreak { get; set; }
}
