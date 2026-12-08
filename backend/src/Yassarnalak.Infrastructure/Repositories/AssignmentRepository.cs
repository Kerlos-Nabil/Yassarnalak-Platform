using Microsoft.EntityFrameworkCore;
using Yassarnalak.Application.Features.Assignments.DTOs;
using Yassarnalak.Application.Interfaces;
using Yassarnalak.Domain.Entities;
using Yassarnalak.Domain.Enums;
using Yassarnalak.Infrastructure.Persistence.Context;

namespace Yassarnalak.Infrastructure.Repositories;

public class AssignmentRepository : IAssignmentRepository
{
    private readonly ApplicationDbContext _context;

    public AssignmentRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public Task<List<string>> GetActiveAssignedChildIdsAsync(
        Guid exerciseId,
        IReadOnlyCollection<string> childIds,
        CancellationToken cancellationToken = default)
    {
        if (childIds.Count == 0)
        {
            return Task.FromResult(new List<string>());
        }

        return _context.Assignments
            .AsNoTracking()
            .Where(a => a.ExerciseId == exerciseId && childIds.Contains(a.ChildId) && a.Status == AssignmentStatus.Assigned)
            .Select(a => a.ChildId)
            .ToListAsync(cancellationToken);
    }

    public void AddRange(IEnumerable<Assignment> assignments) =>
        _context.Assignments.AddRange(assignments);

    public Task<List<ChildAssignmentDto>> GetForChildAsync(
        string childId,
        AssignmentStatus? status,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Assignments
            .AsNoTracking()
            .Where(a => a.ChildId == childId);

        if (status.HasValue)
        {
            query = query.Where(a => a.Status == status.Value);
        }

        return query
            .OrderByDescending(a => a.AssignedAt)
            .ThenByDescending(a => a.Id)
            .Select(a => new ChildAssignmentDto
            {
                AssignmentId = a.Id,
                ExerciseId = a.ExerciseId,
                Title = a.Exercise.Title,
                Status = a.Status,
                AssignedAt = a.AssignedAt,
                CompletedAt = a.CompletedAt,
                IsCorrect = null
            })
            .ToListAsync(cancellationToken);
    }

    public Task<Assignment?> GetByIdTrackedAsync(
        Guid assignmentId,
        CancellationToken cancellationToken = default) =>
        _context.Assignments
            .FirstOrDefaultAsync(a => a.Id == assignmentId, cancellationToken);
}
