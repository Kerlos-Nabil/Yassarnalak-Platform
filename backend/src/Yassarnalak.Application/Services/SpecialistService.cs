using Yassarnalak.Application.DTOs;
using Yassarnalak.Application.Interfaces;
using Yassarnalak.Domain.Entities;
using Yassarnalak.Domain.Exceptions;

namespace Yassarnalak.Application.Services;

public class SpecialistService : ISpecialistService
{
    private readonly IIdentityService _identityService;

    public SpecialistService(IIdentityService identityService)
    {
        _identityService = identityService;
    }

    public async Task RegisterSpecialistAsync(CreateSpecialistDto dto, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        IdentityRegistrationHelper.ValidateRequiredCredentials(dto.FullName, dto.Email, dto.Password);
        IdentityRegistrationHelper.ValidateExperienceYears(dto.ExperienceYears);

        if (string.IsNullOrWhiteSpace(dto.Specialization))
        {
            throw new DomainValidationException("Specialization is required.");
        }

        var email = dto.Email.Trim();
        var specialist = new Specialist
        {
            UserName = email,
            Email = email,
            PhoneNumber = dto.PhoneNumber?.Trim(),
            FullName = dto.FullName.Trim(),
            Governorate = dto.Governorate?.Trim(),
            Area = dto.Area?.Trim(),
            Specialization = dto.Specialization.Trim(),
            ExperienceYears = dto.ExperienceYears,
            Bio = dto.Bio?.Trim()
        };

        await _identityService.CreateUserWithRoleAsync(specialist, dto.Password, "Specialist", cancellationToken);
    }
}
