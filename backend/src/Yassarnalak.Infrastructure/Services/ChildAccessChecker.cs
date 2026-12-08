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

    public async Task<HashSet<string>> GetLinkedChildIdsAsync(
        string professionalId,
        IReadOnlyCollection<string> childIds,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(professionalId) || childIds.Count == 0)
        {
            return new HashSet<string>(StringComparer.Ordinal);
        }

        var linkedIds = await _db.Children
            .AsNoTracking()
            .Where(c =>
                c.IsActive &&
                childIds.Contains(c.Id) &&
                (c.SpecialistId == professionalId || c.DoctorId == professionalId))
            .Select(c => c.Id)
            .ToListAsync(ct);

        return linkedIds.ToHashSet(StringComparer.Ordinal);
    }
}
