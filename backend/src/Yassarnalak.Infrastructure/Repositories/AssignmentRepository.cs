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

    public async Task<List<ChildAssignmentDto>> GetForChildAsync(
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

        var rows = await query
            .OrderByDescending(a => a.AssignedAt)
            .ThenByDescending(a => a.Id)
            .Select(a => new
            {
                a.Id,
                a.ExerciseId,
                a.Exercise.Title,
                a.Exercise.SkillArea,
                a.Exercise.Level,
                a.Exercise.Questions,
                a.Status,
                a.AssignedAt,
                a.CompletedAt
            })
            .ToListAsync(cancellationToken);

        return rows
            .Select(x => new ChildAssignmentDto
            {
                AssignmentId = x.Id,
                ExerciseId = x.ExerciseId,
                Title = x.Title,
                SkillArea = x.SkillArea,
                Level = x.Level,
                QuestionCount = x.Questions.Count,
                Status = x.Status,
                AssignedAt = x.AssignedAt,
                CompletedAt = x.CompletedAt,
                IsCorrect = null
            })
            .ToList();
    }

    public Task<Assignment?> GetByIdTrackedAsync(
        Guid assignmentId,
        CancellationToken cancellationToken = default) =>
        _context.Assignments
            .FirstOrDefaultAsync(a => a.Id == assignmentId, cancellationToken);

    public Task<Assignment?> GetDetailByIdAsync(
        Guid assignmentId,
        CancellationToken cancellationToken = default) =>
        _context.Assignments
            .AsNoTracking()
            .Include(a => a.Exercise)
            .FirstOrDefaultAsync(a => a.Id == assignmentId, cancellationToken);
}
