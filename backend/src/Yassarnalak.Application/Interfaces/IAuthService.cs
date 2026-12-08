using Yassarnalak.Application.DTOs;

namespace Yassarnalak.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto> LoginAsync(LoginDto dto);

    Task<UserProfileDto> GetCurrentUserAsync(string userId);

    Task ChangePasswordAsync(string userId, ChangePasswordDto dto);

    Task ForgotPasswordAsync(ForgotPasswordDto dto);

    Task ResetPasswordAsync(ResetPasswordDto dto);

    Task LogoutAsync(string userId);
}
