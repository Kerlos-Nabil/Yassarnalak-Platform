using Yassarnalak.Application.DTOs;

namespace Yassarnalak.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto> LoginAsync(LoginDto dto, CancellationToken cancellationToken = default);

    Task<UserProfileDto> GetCurrentUserAsync(string userId, CancellationToken cancellationToken = default);

    Task ChangePasswordAsync(string userId, ChangePasswordDto dto, CancellationToken cancellationToken = default);

    Task ForgotPasswordAsync(ForgotPasswordDto dto, CancellationToken cancellationToken = default);

    Task ResetPasswordAsync(ResetPasswordDto dto, CancellationToken cancellationToken = default);

    Task LogoutAsync(string userId, CancellationToken cancellationToken = default);
}
