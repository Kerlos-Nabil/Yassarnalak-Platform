using Microsoft.Extensions.Configuration;
using Yassarnalak.Application.Interfaces;

namespace Yassarnalak.Infrastructure.Services;

// TEMPORARY (T2.1): replace with the real implementation once T1.1 is merged.
// Put a parent id from YOUR local database in appsettings.Development.json
// (git-ignored):  { "Fake": { "ParentId": "<id>" } }
public class FakeCurrentUserService : ICurrentUserService
{
    private readonly IConfiguration _configuration;

    public FakeCurrentUserService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string? UserId => _configuration["Fake:ParentId"];

    public string? Role => "Parent";

    public bool IsVerified => true;
}