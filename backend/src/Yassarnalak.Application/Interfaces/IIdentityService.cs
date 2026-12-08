using Yassarnalak.Domain.Entities;

namespace Yassarnalak.Application.Interfaces;

public interface IIdentityService
{
    Task<ApplicationUser?> FindByEmailOrUserNameAsync(string emailOrUserName, CancellationToken cancellationToken = default);

    Task<ApplicationUser?> FindByEmailAsync(string email, CancellationToken cancellationToken = default);

    Task<ApplicationUser?> FindByNameAsync(string userName, CancellationToken cancellationToken = default);

    Task<ApplicationUser?> FindByIdAsync(string userId, CancellationToken cancellationToken = default);

    Task<bool> CheckPasswordAsync(ApplicationUser user, string password, CancellationToken cancellationToken = default);

    Task<IList<string>> GetRolesAsync(ApplicationUser user, CancellationToken cancellationToken = default);

    Task CreateUserWithRoleAsync(
        ApplicationUser user,
        string? password,
        string roleName,
        CancellationToken cancellationToken = default);

    string HashPassword(ApplicationUser user, string password);

    Task ChangePasswordAsync(
        ApplicationUser user,
        string currentPassword,
        string newPassword,
        CancellationToken cancellationToken = default);

    Task<string> GeneratePasswordResetTokenAsync(
        ApplicationUser user,
        CancellationToken cancellationToken = default);

    Task ResetPasswordAsync(
        ApplicationUser user,
        string token,
        string newPassword,
        CancellationToken cancellationToken = default);

    Task UpdateSecurityStampAsync(ApplicationUser user, CancellationToken cancellationToken = default);
}
