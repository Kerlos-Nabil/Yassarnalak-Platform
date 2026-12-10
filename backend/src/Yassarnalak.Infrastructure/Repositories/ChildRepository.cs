using Microsoft.EntityFrameworkCore;
using Yassarnalak.Application.Interfaces;
using Yassarnalak.Domain.Entities;
using Yassarnalak.Infrastructure.Persistence.Context;

namespace Yassarnalak.Infrastructure.Repositories;

public class ChildRepository : IChildRepository
{
    private readonly ApplicationDbContext _context;

    public ChildRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public Task<bool> ParentExistsAsync(string parentId, CancellationToken cancellationToken = default) =>
        _context.Parents
            .AsNoTracking()
            .AnyAsync(p => p.Id == parentId, cancellationToken);

    public Task<List<Child>> GetActiveByParentAsync(string parentId, CancellationToken cancellationToken = default) =>
        _context.Children
            .AsNoTracking()
            .Where(c => c.ParentId == parentId && c.IsActive)
            .OrderBy(c => c.FullName)
            .ToListAsync(cancellationToken);

    public Task<List<Child>> GetManagedBySpecialistAsync(string specialistId, CancellationToken cancellationToken = default) =>
        _context.Children
            .AsNoTracking()
            .Where(c => c.IsActive && _context.Assignments.Any(a => a.ChildId == c.Id && a.Exercise.SpecialistId == specialistId))
            .OrderBy(c => c.FullName)
            .ToListAsync(cancellationToken);

    public Task<Child?> GetActiveOwnedByIdAsync(string childId, string parentId, CancellationToken cancellationToken = default) =>
        _context.Children
            .FirstOrDefaultAsync(c => c.Id == childId && c.ParentId == parentId && c.IsActive, cancellationToken);

    public Task<Child?> GetActiveOwnedByIdReadOnlyAsync(string childId, string parentId, CancellationToken cancellationToken = default) =>
        _context.Children
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == childId && c.ParentId == parentId && c.IsActive, cancellationToken);

    public Task<Child?> GetByIdTrackedAsync(string childId, CancellationToken cancellationToken = default) =>
        _context.Children
            .FirstOrDefaultAsync(c => c.Id == childId && c.IsActive, cancellationToken);
}
