using Yassarnalak.Application.DTOs;
using Yassarnalak.Application.Interfaces;
using Yassarnalak.Domain.Entities;

namespace Yassarnalak.Application.Services;

public class ParentService : IParentService
{
    private readonly IIdentityService _identityService;

    public ParentService(IIdentityService identityService)
    {
        _identityService = identityService;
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

        await _identityService.CreateUserWithRoleAsync(parent, dto.Password, "Parent", cancellationToken);
    }
}
