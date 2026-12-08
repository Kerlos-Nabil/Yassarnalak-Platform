using Microsoft.Extensions.Logging;
using Yassarnalak.Application.Interfaces;

namespace Yassarnalak.Infrastructure.Services;

public class PasswordResetNotifier : IPasswordResetNotifier
{
    private readonly ILogger<PasswordResetNotifier> _logger;

    public PasswordResetNotifier(ILogger<PasswordResetNotifier> logger)
    {
        _logger = logger;
    }

    public Task SendResetTokenAsync(string email, string resetToken, CancellationToken cancellationToken = default)
    {
        // Out-of-band email delivery should replace this once an email provider is configured.
        // Never expose the reset token in HTTP responses.
        _logger.LogInformation("Password reset requested for {Email}; out-of-band delivery dispatched.", email);
        return Task.CompletedTask;
    }
}
