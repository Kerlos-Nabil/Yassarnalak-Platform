using Yassarnalak.Domain.Entities;

namespace Yassarnalak.Application.Interfaces;

public interface IExerciseTemplateRepository
{
    Task<List<ExerciseTemplate>> GetAllOrderedAsync(CancellationToken cancellationToken = default);

    Task<ExerciseTemplate?> GetByIdReadOnlyAsync(string id, CancellationToken cancellationToken = default);
}
