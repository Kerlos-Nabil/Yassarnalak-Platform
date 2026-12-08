using Microsoft.EntityFrameworkCore;
using Yassarnalak.Application.Interfaces;

namespace Yassarnalak.Infrastructure.Services;

public class ChildAccessChecker : IChildAccessChecker
{
    private readonly IApplicationDbContext _db;

    public ChildAccessChecker(IApplicationDbContext db)
    {
        _db = db;
    }

    public Task<bool> IsParentOfAsync(string parentId, string childId, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(parentId) || string.IsNullOrWhiteSpace(childId))
        {
            return Task.FromResult(false);
        }

        return _db.Children
            .AsNoTracking()
            .AnyAsync(c => c.Id == childId && c.ParentId == parentId && c.IsActive, ct);
    }

    public Task<bool> IsLinkedAsync(string professionalId, string childId, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(professionalId) || string.IsNullOrWhiteSpace(childId))
        {
            return Task.FromResult(false);
        }

        return _db.Children
            .AsNoTracking()
            .AnyAsync(
                c => c.Id == childId &&
                     c.IsActive &&
                     (c.SpecialistId == professionalId || c.DoctorId == professionalId),
                ct);
    }
}
