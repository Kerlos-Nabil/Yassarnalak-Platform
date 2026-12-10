using Yassarnalak.Application.Features.Assignments.DTOs;
using Yassarnalak.Domain.Entities;
using Yassarnalak.Domain.Enums;

namespace Yassarnalak.Application.Interfaces;

public interface IAssignmentRepository
{
    Task<List<string>> GetActiveAssignedChildIdsAsync(
        Guid exerciseId,
        IReadOnlyCollection<string> childIds,
        CancellationToken cancellationToken = default);

    void AddRange(IEnumerable<Assignment> assignments);

    Task<List<ChildAssignmentDto>> GetForChildAsync(
        string childId,
        AssignmentStatus? status,
        CancellationToken cancellationToken = default);

    Task<Assignment?> GetByIdTrackedAsync(
        Guid assignmentId,
        CancellationToken cancellationToken = default);

    Task<Assignment?> GetDetailByIdAsync(
        Guid assignmentId,
        CancellationToken cancellationToken = default);
}
