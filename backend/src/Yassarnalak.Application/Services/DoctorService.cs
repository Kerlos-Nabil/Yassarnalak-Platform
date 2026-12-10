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

        if (doctorDto.Specialty.Trim().Length > 100)
        {
            throw new DomainValidationException("Specialty cannot exceed 100 characters.");
        }

        if (doctorDto.LicenseNo?.Trim().Length > 100)
        {
            throw new DomainValidationException("License number cannot exceed 100 characters.");
        }

        if (doctorDto.ClinicName?.Trim().Length > 150)
        {
            throw new DomainValidationException("Clinic name cannot exceed 150 characters.");
        }

        if (doctorDto.ClinicAddress?.Trim().Length > 255)
        {
            throw new DomainValidationException("Clinic address cannot exceed 255 characters.");
        }

        if (doctorDto.Price is < 0 or > 100000)
        {
            throw new DomainValidationException("Price must be between 0 and 100000.");
        }

        if (doctorDto.Bio?.Trim().Length > 2000)
        {
            throw new DomainValidationException("Bio cannot exceed 2000 characters.");
        }

        var clinicName = string.IsNullOrWhiteSpace(doctorDto.ClinicName) ? null : doctorDto.ClinicName.Trim();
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
            LicenseNo = string.IsNullOrWhiteSpace(doctorDto.LicenseNo) ? null : doctorDto.LicenseNo.Trim(),
            ClinicName = clinicName,
            Workplace = clinicName,
            ClinicAddress = string.IsNullOrWhiteSpace(doctorDto.ClinicAddress) ? null : doctorDto.ClinicAddress.Trim(),
            ExperienceYears = doctorDto.ExperienceYears,
            Price = doctorDto.Price ?? 0m,
            Bio = string.IsNullOrWhiteSpace(doctorDto.Bio) ? null : doctorDto.Bio.Trim()
        };

        await _identityService.CreateUserWithRoleAsync(doctor, doctorDto.Password, "Doctor", cancellationToken);
    }
}
