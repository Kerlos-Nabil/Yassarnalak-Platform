using Microsoft.EntityFrameworkCore;
using Yassarnalak.Application.Interfaces;
using Yassarnalak.Infrastructure.Persistence.Context;

namespace Yassarnalak.Infrastructure.Services;

public class ChildAccessChecker : IChildAccessChecker
{
    private readonly ApplicationDbContext _db;

    public ChildAccessChecker(ApplicationDbContext db)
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
