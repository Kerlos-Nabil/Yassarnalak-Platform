using Yassarnalak.Domain.Enums;

namespace Yassarnalak.Application.Features.Assignments.DTOs;

public class AssignmentCreatedDto
{
    public Guid AssignmentId { get; set; }

    public string ChildId { get; set; } = null!;

    public AssignmentStatus Status { get; set; }

    public DateTimeOffset AssignedAt { get; set; }
}
