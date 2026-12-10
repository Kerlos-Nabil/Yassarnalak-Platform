using Yassarnalak.Application.Features.Exercises.DTOs;
using Yassarnalak.Domain.Entities;

namespace Yassarnalak.Application.Interfaces;

public interface IExerciseRepository
{
    void Add(Exercise exercise);

    Task<Exercise?> GetOwnedAsync(
        string specialistId,
        Guid id,
        bool asNoTracking = false,
        bool includeTemplate = false,
        CancellationToken cancellationToken = default);

    Task<(List<ExerciseListItemDto> Items, int TotalCount)> ListMineAsync(
        string specialistId,
        ExerciseListQuery query,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task RemoveAsync(Exercise exercise, CancellationToken cancellationToken = default);
}
