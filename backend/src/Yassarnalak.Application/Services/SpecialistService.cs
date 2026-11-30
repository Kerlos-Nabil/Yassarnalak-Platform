using Microsoft.AspNetCore.Identity;
using Yassarnalak.Application.DTOs;
using Yassarnalak.Application.Interfaces;
using Yassarnalak.Domain.Entities;

namespace Yassarnalak.Application.Services;

public class SpecialistService : ISpecialistService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public SpecialistService(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task RegisterSpecialistAsync(CreateSpecialistDto dto)
    {
        var specialist = new Specialist
        {
            UserName = dto.Email,
            Email = dto.Email,
            PhoneNumber = dto.PhoneNumber,
            FullName = dto.FullName,
            Governorate = dto.Governorate,
            Area = dto.Area,
            Specialization = dto.Specialization,
            ExperienceYears = dto.ExperienceYears,
            Bio = dto.Bio
        };

        var result = await _userManager.CreateAsync(specialist, dto.Password);

        if (!result.Succeeded)
        {
            throw new InvalidOperationException(string.Join(", ", result.Errors.Select(e => e.Description)));
        }

        if (!await _roleManager.RoleExistsAsync("Specialist"))
        {
            await _roleManager.CreateAsync(new IdentityRole("Specialist"));
        }

        await _userManager.AddToRoleAsync(specialist, "Specialist");
    }
}
