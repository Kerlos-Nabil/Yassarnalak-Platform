using Microsoft.EntityFrameworkCore;
using Yassarnalak.Application.Features.Assignments.DTOs;
using Yassarnalak.Application.Interfaces;
using Yassarnalak.Domain.Entities;
using Yassarnalak.Domain.Enums;
using Yassarnalak.Domain.Exceptions;

namespace Yassarnalak.Application.Features.Assignments;

public class AssignmentService : IAssignmentService
{
    private const int MaxChildrenPerRequest = 50;

    private readonly IApplicationDbContext _db;
    private readonly IChildAccessChecker _access;

    public AssignmentService(IApplicationDbContext db, IChildAccessChecker access)
    {
        _db = db;
        _access = access;
    }

    // #47
    public async Task<List<AssignmentCreatedDto>> AssignAsync(
        string specialistId,
        Guid exerciseId,
        AssignExerciseDto dto,
        CancellationToken ct = default)
    {
        // Tracked: Assignment.Create reads it. Not-mine and missing both give 404.
        var exercise = await _db.Exercises
            .FirstOrDefaultAsync(e => e.Id == exerciseId && e.SpecialistId == specialistId, ct)
            ?? throw new NotFoundException("Exercise not found.");

        // Clean the input: trim, drop blanks, drop duplicates (the same child twice is one assignment).
        var childIds = dto.ChildIds
            .Where(id => !string.IsNullOrWhiteSpace(id))
            .Select(id => id.Trim())
            .Distinct(StringComparer.Ordinal)
            .ToList();

        if (childIds.Count == 0)
        {
            throw new DomainValidationException("Select at least one child.");
        }

        if (childIds.Count > MaxChildrenPerRequest)
        {
            throw new DomainValidationException(
                $"You can assign to at most {MaxChildrenPerRequest} children at once.");
        }

        // Rule 4: EVERY child must be linked to this specialist. All or nothing:
        // we collect all the invalid ids first, so nothing is saved if even one fails.
        var notLinked = new List<string>();
        foreach (var childId in childIds)
        {
            if (!await _access.IsLinkedAsync(specialistId, childId, ct))
            {
                notLinked.Add(childId);
            }
        }

        if (notLinked.Count > 0)
        {
            throw new ForbiddenException(
                $"You are not linked to these children: {string.Join(", ", notLinked)}.");
        }

        var alreadyAssigned = await _db.Assignments
            .AsNoTracking()
            .Where(a => a.ExerciseId == exerciseId && childIds.Contains(a.ChildId) && a.Status == AssignmentStatus.Assigned)
            .Select(a => a.ChildId)
            .ToListAsync(ct);

        if (alreadyAssigned.Count > 0)
        {
            throw new ConflictException(
                $"This exercise already has an active assignment for: {string.Join(", ", alreadyAssigned)}.");
        }

        // Assignment.Create enforces "published only" (409) before anything is added.
        var assignments = childIds
            .Select(childId => Assignment.Create(exercise, childId, specialistId))
            .ToList();

        _db.Assignments.AddRange(assignments);
        await _db.SaveChangesAsync(ct); // one transaction: all rows or none

        // TODO(T1.6): notify each child once notifications exist.

        return assignments
            .Select(a => new AssignmentCreatedDto
            {
                AssignmentId = a.Id,
                ChildId = a.ChildId,
                Status = a.Status,
                AssignedAt = a.AssignedAt
            })
            .ToList();
    }

    // #48
    public async Task<List<ChildAssignmentDto>> GetForChildAsync(
        string userId,
        string role,
        string childId,
        AssignmentStatus? status,
        CancellationToken ct = default)
    {
        await EnsureCanReadChildAsync(userId, role, childId, ct);

        var query = _db.Assignments
            .AsNoTracking()
            .Where(a => a.ChildId == childId);

        if (status.HasValue)
        {
            query = query.Where(a => a.Status == status.Value);
        }

        return await query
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
                IsCorrect = null // filled once Member 4's attempts exist
            })
            .ToListAsync(ct);
    }

    // Rule 5 for parents (404: do not reveal that another family's child exists),
    // rule 4 for professionals (403). Anyone else has no access.
    private async Task EnsureCanReadChildAsync(
        string userId,
        string role,
        string childId,
        CancellationToken ct)
    {
        if (string.Equals(role, "Parent", StringComparison.OrdinalIgnoreCase))
        {
            if (!await _access.IsParentOfAsync(userId, childId, ct))
            {
                throw new NotFoundException("Child not found.");
            }

            return;
        }

        if (string.Equals(role, "Specialist", StringComparison.OrdinalIgnoreCase)
            || string.Equals(role, "Doctor", StringComparison.OrdinalIgnoreCase))
        {
            if (!await _access.IsLinkedAsync(userId, childId, ct))
            {
                throw new ForbiddenException("You are not linked to this child.");
            }

            return;
        }

        throw new ForbiddenException();
    }
}
