using Microsoft.AspNetCore.Identity;
using Yassarnalak.Application.DTOs;
using Yassarnalak.Application.Interfaces;
using Yassarnalak.Domain.Entities;

namespace Yassarnalak.Application.Services;

public class ParentService : IParentService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public ParentService(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task RegisterParentAsync(CreateParentDto dto)
    {
        var parent = new Parent
        {
            UserName = dto.Email,
            Email = dto.Email,
            PhoneNumber = dto.PhoneNumber,
            FullName = dto.FullName,
            Governorate = dto.Governorate,
            Area = dto.Area,
            Address = dto.Address,
            RelationType = dto.RelationType
        };

        var result = await _userManager.CreateAsync(parent, dto.Password);

        if (!result.Succeeded)
        {
            throw new InvalidOperationException(string.Join(", ", result.Errors.Select(e => e.Description)));
        }

        if (!await _roleManager.RoleExistsAsync("Parent"))
        {
            await _roleManager.CreateAsync(new IdentityRole("Parent"));
        }

        await _userManager.AddToRoleAsync(parent, "Parent");
    }
}
