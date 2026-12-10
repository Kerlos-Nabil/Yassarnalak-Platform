using Yassarnalak.Application.DTOs;

namespace Yassarnalak.Application.Interfaces;

public interface IChildService
{
    Task<ChildDto> CreateChildAsync(CreateChildDto dto, CancellationToken cancellationToken = default);

    Task<List<ChildDto>> GetMyChildrenAsync(CancellationToken cancellationToken = default);

    Task<List<ChildDto>> GetManagedChildrenAsync(string specialistId, CancellationToken cancellationToken = default);

    Task<ChildDto> GetChildAsync(string id, CancellationToken cancellationToken = default);

    Task<ChildDto> UpdateChildAsync(string id, UpdateChildDto dto, CancellationToken cancellationToken = default);

    Task DeactivateChildAsync(string id, CancellationToken cancellationToken = default);

    Task ResetPinAsync(string id, ResetPinDto dto, CancellationToken cancellationToken = default);
}