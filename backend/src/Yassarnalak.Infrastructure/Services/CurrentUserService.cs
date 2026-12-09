using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Yassarnalak.Application.Interfaces;

namespace Yassarnalak.Infrastructure.Services;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public string? UserId
    {
        get
        {
            var user = _httpContextAccessor.HttpContext?.User;
            if (user?.Identity?.IsAuthenticated == true)
            {
                return user.FindFirstValue(ClaimTypes.NameIdentifier)
                    ?? user.FindFirstValue("sub");
            }

            return null;
        }
    }

    public string? Role
    {
        get
        {
            var user = _httpContextAccessor.HttpContext?.User;
            if (user?.Identity?.IsAuthenticated == true)
            {
                return user.FindFirstValue(ClaimTypes.Role);
            }

            return null;
        }
    }

    public bool IsVerified
    {
        get
        {
            var user = _httpContextAccessor.HttpContext?.User;
            if (user?.Identity?.IsAuthenticated != true)
            {
                return false;
            }

            var verificationClaim = user.FindFirstValue("verification_status");
            return string.IsNullOrEmpty(verificationClaim) ||
                   string.Equals(verificationClaim, "Approved", StringComparison.OrdinalIgnoreCase);
        }
    }
}
