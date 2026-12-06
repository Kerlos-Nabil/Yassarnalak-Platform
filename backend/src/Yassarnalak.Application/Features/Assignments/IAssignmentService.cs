using Yassarnalak.Application.Features.Assignments.DTOs;

namespace Yassarnalak.Application.Features.Assignments;

public interface IAssignmentService
{
    // #47
    Task<List<AssignmentCreatedDto>> AssignAsync(
        string specialistId,
        Guid exerciseId,
        AssignExerciseDto dto,
        CancellationToken ct = default);
}
