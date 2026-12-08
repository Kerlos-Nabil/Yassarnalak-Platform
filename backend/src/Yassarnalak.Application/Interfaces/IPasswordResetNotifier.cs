namespace Yassarnalak.Application.Interfaces;

/// <summary>
/// Dispatches password reset tokens out-of-band (never via HTTP responses).
/// </summary>
public interface IPasswordResetNotifier
{
    Task SendResetTokenAsync(string email, string resetToken, CancellationToken cancellationToken = default);
}
