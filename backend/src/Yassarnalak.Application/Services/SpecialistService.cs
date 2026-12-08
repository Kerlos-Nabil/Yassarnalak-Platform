using Microsoft.AspNetCore.Identity;
using Yassarnalak.Application.DTOs;
using Yassarnalak.Application.Interfaces;
using Yassarnalak.Domain.Entities;
using Yassarnalak.Domain.Exceptions;

namespace Yassarnalak.Application.Services;

public class SpecialistService : ISpecialistService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly IApplicationDbContext _context;

    public SpecialistService(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        IApplicationDbContext context)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _context = context;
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

        await IdentityRegistrationHelper.CreateUserWithRoleAsync(
            _context, _userManager, _roleManager, specialist, dto.Password, "Specialist", cancellationToken);
    }
}
