using Yassarnalak.Application.DTOs;

namespace Yassarnalak.Application.Interfaces;

public interface IChildService
{
    Task<ChildDto> CreateChildAsync(CreateChildDto dto);

    Task<List<ChildDto>> GetMyChildrenAsync();

    Task<ChildDto> GetChildAsync(string id);

    Task<ChildDto> UpdateChildAsync(string id, UpdateChildDto dto);

    Task DeactivateChildAsync(string id);

    Task ResetPinAsync(string id, ResetPinDto dto);
}