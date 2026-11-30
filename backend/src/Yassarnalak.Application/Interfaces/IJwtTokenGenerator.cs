using Yassarnalak.Domain.Entities;

namespace Yassarnalak.Application.Interfaces;

public interface IJwtTokenGenerator
{
    string GenerateToken(ApplicationUser user, IEnumerable<string> roles);
}
