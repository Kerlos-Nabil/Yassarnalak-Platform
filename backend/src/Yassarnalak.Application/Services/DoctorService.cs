using Microsoft.AspNetCore.Identity;
using Yassarnalak.Application.DTOs;
using Yassarnalak.Application.Interfaces;
using Yassarnalak.Domain.Entities;

namespace Yassarnalak.Application.Services;

public class DoctorService : IDoctorService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public DoctorService(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task CreateDoctorAsync(CreateDoctorDto doctorDto)
    {
        var doctor = new Doctor
        {
            UserName = doctorDto.Email,
            Email = doctorDto.Email,
            PhoneNumber = doctorDto.PhoneNumber,
            FullName = doctorDto.FullName,
            Governorate = doctorDto.Governorate,
            Area = doctorDto.Area,
            Specialty = doctorDto.Specialty,
            ClinicName = doctorDto.ClinicName,
            ClinicAddress = doctorDto.ClinicAddress,
            ExperienceYears = doctorDto.ExperienceYears,
            Bio = doctorDto.Bio
        };

        var result = await _userManager.CreateAsync(doctor, doctorDto.Password);

        if (!result.Succeeded)
        {
            throw new InvalidOperationException(string.Join(", ", result.Errors.Select(e => e.Description)));
        }

        if (!await _roleManager.RoleExistsAsync("Doctor"))
        {
            await _roleManager.CreateAsync(new IdentityRole("Doctor"));
        }

        await _userManager.AddToRoleAsync(doctor, "Doctor");
    }
}
