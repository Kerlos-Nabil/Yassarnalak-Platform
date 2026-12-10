using Yassarnalak.Application.Features.Assignments.DTOs;
using Yassarnalak.Domain.Enums;

namespace Yassarnalak.Application.Features.Assignments;

public interface IAssignmentService
{
    // #47
    Task<List<AssignmentCreatedDto>> AssignAsync(
        string specialistId,
        Guid exerciseId,
        AssignExerciseDto dto,
        CancellationToken ct = default);

    // #48
    Task<List<ChildAssignmentDto>> GetForChildAsync(
        string userId,
        string role,
        string childId,
        AssignmentStatus? status,
        CancellationToken ct = default);

    Task<ChildAssignmentDetailDto> GetDetailAsync(
        string userId,
        string role,
        Guid assignmentId,
        CancellationToken ct = default);

    Task<SubmitAssignmentResultDto> SubmitAsync(
        string userId,
        string role,
        Guid assignmentId,
        CancellationToken ct = default);
}
