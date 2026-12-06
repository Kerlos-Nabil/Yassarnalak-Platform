using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Yassarnalak.Application.Interfaces;

namespace Yassarnalak.Infrastructure.Services.Development;

/// <summary>
/// DEVELOPMENT ONLY stand-in until Member 2's real IChildAccessChecker is registered.
/// - IsParentOf is the REAL rule (it only needs the child's ParentId).
/// - IsLinked is FAKE: any existing, active child counts as linked, unless you restrict it with
///   "Development:LinkedChildIds": [ "child-id-1" ] in appsettings.Development.json,
///   which lets you test the 403 path.
/// </summary>
public class DevelopmentChildAccessChecker : IChildAccessChecker
{
    private readonly IApplicationDbContext _db;
    private readonly IConfiguration _configuration;

    public DevelopmentChildAccessChecker(IApplicationDbContext db, IConfiguration configuration)
    {
        _db = db;
        _configuration = configuration;
    }

    public Task<bool> IsParentOfAsync(string parentId, string childId, CancellationToken ct = default) =>
        _db.Children.AnyAsync(c => c.Id == childId && c.ParentId == parentId && c.IsActive, ct);

    public async Task<bool> IsLinkedAsync(string professionalId, string childId, CancellationToken ct = default)
    {
        var allowed = _configuration.GetSection("Development:LinkedChildIds").Get<string[]>();
        if (allowed is { Length: > 0 } && !allowed.Contains(childId))
        {
            return false;
        }

        return await _db.Children.AnyAsync(c => c.Id == childId && c.IsActive, ct);
    }
}
