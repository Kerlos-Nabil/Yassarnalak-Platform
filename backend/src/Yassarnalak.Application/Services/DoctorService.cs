using Yassarnalak.Application.DTOs;
using Yassarnalak.Application.Interfaces;
using Yassarnalak.Domain.Entities;
using Yassarnalak.Domain.Exceptions;

namespace Yassarnalak.Application.Services;

public class DoctorService : IDoctorService
{
    private readonly IIdentityService _identityService;

    public DoctorService(IIdentityService identityService)
    {
        _identityService = identityService;
    }

    public async Task CreateDoctorAsync(CreateDoctorDto doctorDto, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(doctorDto);
        IdentityRegistrationHelper.ValidateRequiredCredentials(doctorDto.FullName, doctorDto.Email, doctorDto.Password);
        IdentityRegistrationHelper.ValidateExperienceYears(doctorDto.ExperienceYears);

        if (string.IsNullOrWhiteSpace(doctorDto.Specialty))
        {
            throw new DomainValidationException("Specialty is required.");
        }

        var email = doctorDto.Email.Trim();
        var doctor = new Doctor
        {
            UserName = email,
            Email = email,
            PhoneNumber = doctorDto.PhoneNumber?.Trim(),
            FullName = doctorDto.FullName.Trim(),
            Governorate = doctorDto.Governorate?.Trim(),
            Area = doctorDto.Area?.Trim(),
            Specialty = doctorDto.Specialty.Trim(),
            ClinicName = doctorDto.ClinicName?.Trim(),
            ClinicAddress = doctorDto.ClinicAddress?.Trim(),
            ExperienceYears = doctorDto.ExperienceYears,
            Bio = doctorDto.Bio?.Trim()
        };

        await _identityService.CreateUserWithRoleAsync(doctor, doctorDto.Password, "Doctor", cancellationToken);
    }
}
