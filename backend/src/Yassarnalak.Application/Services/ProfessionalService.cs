




using Yassarnalak.Application.DTOs;
using Yassarnalak.Application.Interfaces;

namespace Yassarnalak.Application.Services;

public class ProfessionalService : IProfessionalService
{
    private readonly IProfessionalRepository _repository;

    public ProfessionalService(IProfessionalRepository repository)
    {
        _repository = repository;
    }

    public async Task<PaginationResponseDto<ProfessionalDto>> GetProfessionalsAsync(
        ProfessionalQueryDto query)
    {
        return await _repository.GetProfessionalsAsync(query);
    }

    public async Task<ProfessionalProfileDto?> GetProfessionalByIdAsync(string id)
    {
        return await _repository.GetProfessionalByIdAsync(id);
    }

    public async Task<bool> UpdateProfessionalAsync(
        string professionalId,
        UpdateProfessionalDto dto)
    {
        return await _repository.UpdateProfessionalAsync(professionalId, dto);
    }

    public async Task<List<AvailabilityDayDto>> GetProfessionalAvailabilityAsync(
        string professionalId,
        int days)
    {
        return await _repository.GetProfessionalAvailabilityAsync(professionalId, days);
    }

    // Endpoint 21: Get linked children
    public async Task<List<LinkedChildDto>> GetMyChildrenAsync(string professionalId)
    {
        return await _repository.GetMyChildrenAsync(professionalId);
    }
}

