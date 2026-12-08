using Microsoft.AspNetCore.Identity;
using Yassarnalak.Application.DTOs;
using Yassarnalak.Application.Interfaces;
using Yassarnalak.Domain.Entities;

namespace Yassarnalak.Application.Services;

public class ParentService : IParentService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly IApplicationDbContext _context;

    public ParentService(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        IApplicationDbContext context)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _context = context;
    }

    public async Task RegisterParentAsync(CreateParentDto dto, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        IdentityRegistrationHelper.ValidateRequiredCredentials(dto.FullName, dto.Email, dto.Password);

        var email = dto.Email.Trim();
        var parent = new Parent
        {
            UserName = email,
            Email = email,
            PhoneNumber = dto.PhoneNumber?.Trim(),
            FullName = dto.FullName.Trim(),
            Governorate = dto.Governorate?.Trim(),
            Area = dto.Area?.Trim(),
            Address = dto.Address?.Trim(),
            RelationType = dto.RelationType?.Trim()
        };

        await IdentityRegistrationHelper.CreateUserWithRoleAsync(
            _context, _userManager, _roleManager, parent, dto.Password, "Parent", cancellationToken);
    }
}
