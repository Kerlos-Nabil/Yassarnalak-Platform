using Yassarnalak.Application.DTOs;

namespace Yassarnalak.Application.Interfaces;

public interface ISpecialistService
{
    Task RegisterSpecialistAsync(CreateSpecialistDto dto, CancellationToken cancellationToken = default);
}
