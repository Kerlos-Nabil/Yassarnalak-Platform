using Yassarnalak.Domain.Entities;

namespace Yassarnalak.Application.Interfaces;

public interface IChildRepository
{
    Task<bool> ParentExistsAsync(string parentId, CancellationToken cancellationToken = default);

    Task<List<Child>> GetActiveByParentAsync(string parentId, CancellationToken cancellationToken = default);

    Task<List<Child>> GetManagedBySpecialistAsync(string specialistId, CancellationToken cancellationToken = default);

    Task<Child?> GetActiveOwnedByIdAsync(string childId, string parentId, CancellationToken cancellationToken = default);

    Task<Child?> GetActiveOwnedByIdReadOnlyAsync(string childId, string parentId, CancellationToken cancellationToken = default);

    Task<Child?> GetByIdTrackedAsync(string childId, CancellationToken cancellationToken = default);
}
