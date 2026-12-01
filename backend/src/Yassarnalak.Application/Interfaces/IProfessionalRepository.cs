




using Yassarnalak.Application.DTOs;

namespace Yassarnalak.Application.Interfaces;

public interface IProfessionalRepository
{
    Task<PaginationResponseDto<ProfessionalDto>> GetProfessionalsAsync(
        ProfessionalQueryDto query);

    Task<ProfessionalProfileDto?> GetProfessionalByIdAsync(string id);

    Task<bool> UpdateProfessionalAsync(
        string professionalId,
        UpdateProfessionalDto dto);

    Task<List<AvailabilityDayDto>> GetProfessionalAvailabilityAsync(
        string professionalId,
        int days);

    // Endpoint 21: Get linked children
    Task<List<LinkedChildDto>> GetMyChildrenAsync(string professionalId);
}
