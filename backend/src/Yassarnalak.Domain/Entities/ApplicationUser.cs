using Microsoft.AspNetCore.Identity;
using Yassarnalak.Domain.Enums;
namespace Yassarnalak.Domain.Entities;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = null!;

    public bool IsActive { get; set; } = true;

    public UserStatus Status { get; set; } = UserStatus.Active;

    public string? Governorate { get; set; }

    public string? Area { get; set; }

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public void Activate()
    {
        IsActive = true;
        Status = UserStatus.Active;
    }

    public void Disable(UserStatus status = UserStatus.Inactive)
    {
        if (status == UserStatus.Active)
        {
            throw new ArgumentException("Disable status cannot be Active.", nameof(status));
        }

        IsActive = false;
        Status = status;
    }
}
