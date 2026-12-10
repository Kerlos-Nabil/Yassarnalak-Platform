using Yassarnalak.Application.Common;
using Yassarnalak.Application.Features.Assignments.DTOs;
using Yassarnalak.Application.Features.Exercises;
using Yassarnalak.Application.Interfaces;
using Yassarnalak.Domain.Entities;
using Yassarnalak.Domain.Enums;
using Yassarnalak.Domain.Exceptions;

namespace Yassarnalak.Application.Features.Assignments;

public class AssignmentService : IAssignmentService
{
    private const int MaxChildrenPerRequest = 50;
    private const int PointsPerCompletedTask = 3;

    private readonly IAssignmentRepository _assignments;
    private readonly IExerciseRepository _exercises;
    private readonly IChildRepository _children;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IChildAccessChecker _access;

    public AssignmentService(
        IAssignmentRepository assignments,
        IExerciseRepository exercises,
        IChildRepository children,
        IUnitOfWork unitOfWork,
        IChildAccessChecker access)
    {
        _assignments = assignments;
        _exercises = exercises;
        _children = children;
        _unitOfWork = unitOfWork;
        _access = access;
    }

    // #47
    public async Task<List<AssignmentCreatedDto>> AssignAsync(
        string specialistId,
        Guid exerciseId,
        AssignExerciseDto dto,
        CancellationToken ct = default)
    {
        var exercise = await _exercises.GetOwnedAsync(specialistId, exerciseId, cancellationToken: ct)
            ?? throw new NotFoundException("Exercise not found.");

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

        var linkedChildIds = await _access.GetLinkedChildIdsAsync(specialistId, childIds, ct);
        var notLinked = childIds.Where(id => !linkedChildIds.Contains(id)).ToList();

        if (notLinked.Count > 0)
        {
            throw new ForbiddenException(
                $"You are not linked to these children: {string.Join(", ", notLinked)}.");
        }

        var alreadyAssigned = await _assignments.GetActiveAssignedChildIdsAsync(exerciseId, childIds, ct);
        if (alreadyAssigned.Count > 0)
        {
            throw new ConflictException(
                $"This exercise already has an active assignment for: {string.Join(", ", alreadyAssigned)}.");
        }

        var assignments = childIds
            .Select(childId => Assignment.Create(exercise, childId, specialistId))
            .ToList();

        _assignments.AddRange(assignments);
        await _unitOfWork.SaveChangesAsync(ct);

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

        return await _assignments.GetForChildAsync(childId, status, ct);
    }

    public async Task<ChildAssignmentDetailDto> GetDetailAsync(
        string userId,
        string role,
        Guid assignmentId,
        CancellationToken ct = default)
    {
        var assignment = await _assignments.GetDetailByIdAsync(assignmentId, ct)
            ?? throw new NotFoundException("Assignment not found.");

        await EnsureCanReadChildAsync(userId, role, assignment.ChildId, ct);

        return new ChildAssignmentDetailDto
        {
            AssignmentId = assignment.Id,
            ExerciseId = assignment.ExerciseId,
            ChildId = assignment.ChildId,
            Title = assignment.Exercise.Title,
            SkillArea = assignment.Exercise.SkillArea,
            Level = assignment.Exercise.Level,
            Status = assignment.Status,
            AssignedAt = assignment.AssignedAt,
            CompletedAt = assignment.CompletedAt,
            AudioText = assignment.Exercise.AudioText,
            Questions = assignment.Exercise.Questions.Select(q => q.ToDto()).ToList()
        };
    }

    public async Task<SubmitAssignmentResultDto> SubmitAsync(
        string userId,
        string role,
        Guid assignmentId,
        CancellationToken ct = default)
    {
        var assignment = await _assignments.GetByIdTrackedAsync(assignmentId, ct)
            ?? throw new NotFoundException("Assignment not found.");

        await EnsureCanSubmitForChildAsync(userId, role, assignment.ChildId, ct);

        var child = await _children.GetByIdTrackedAsync(assignment.ChildId, ct)
            ?? throw new NotFoundException("Child not found.");

        var pointsAwarded = 0;
        if (assignment.Status != AssignmentStatus.Completed)
        {
            assignment.MarkCompleted();
            pointsAwarded = PointsPerCompletedTask;
            child.RecordTaskCompletion(EgyptClock.Today(), pointsAwarded);
            await _unitOfWork.SaveChangesAsync(ct);
        }

        return new SubmitAssignmentResultDto
        {
            AssignmentId = assignment.Id,
            ChildId = assignment.ChildId,
            Status = assignment.Status,
            CompletedAt = assignment.CompletedAt,
            PointsAwarded = pointsAwarded,
            TotalPoints = child.Points,
            CurrentStreak = child.CurrentStreak,
            LongestStreak = child.LongestStreak
        };
    }

    private async Task EnsureCanSubmitForChildAsync(
        string userId,
        string role,
        string childId,
        CancellationToken ct)
    {
        if (string.Equals(role, "Child", StringComparison.OrdinalIgnoreCase))
        {
            if (!string.Equals(userId, childId, StringComparison.Ordinal))
            {
                throw new ForbiddenException();
            }

            return;
        }

        if (string.Equals(role, "Parent", StringComparison.OrdinalIgnoreCase))
        {
            if (!await _access.IsParentOfAsync(userId, childId, ct))
            {
                throw new NotFoundException("Assignment not found.");
            }

            return;
        }

        throw new ForbiddenException();
    }

    // Rule 5 for parents (404: do not reveal that another family's child exists),
    // rule 4 for professionals (403). Children can read only their own assignments.
    private async Task EnsureCanReadChildAsync(
        string userId,
        string role,
        string childId,
        CancellationToken ct)
    {
        if (string.Equals(role, "Child", StringComparison.OrdinalIgnoreCase))
        {
            if (!string.Equals(userId, childId, StringComparison.Ordinal))
            {
                throw new ForbiddenException();
            }

            return;
        }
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
