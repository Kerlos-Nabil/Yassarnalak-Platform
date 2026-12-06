using Yassarnalak.Domain.Enums;
using Yassarnalak.Domain.Exceptions;

namespace Yassarnalak.Domain.Entities;

/// <summary>One exercise given to one child. The same exercise can be assigned again later.</summary>
public class Assignment
{
    // EF Core needs a parameterless constructor; use Create() everywhere else.
    private Assignment()
    {
    }

    public Guid Id { get; private set; }

    public Guid ExerciseId { get; private set; }

    /// <summary>Child ids are Identity user ids (strings).</summary>
    public string ChildId { get; private set; } = null!;

    /// <summary>The specialist who assigned it.</summary>
    public string AssignedBy { get; private set; } = null!;

    public DateTimeOffset AssignedAt { get; private set; }

    public AssignmentStatus Status { get; private set; }

    public DateTimeOffset? CompletedAt { get; private set; }

    // Navigation property (used by queries that need the exercise title).
    public Exercise Exercise { get; private set; } = null!;

    /// <summary>
    /// Only the owner can assign, and only a published exercise (drafts are never visible
    /// to a child, archived exercises are out of new assignments).
    /// </summary>
    public static Assignment Create(Exercise exercise, string childId, string assignedBy)
    {
        ArgumentNullException.ThrowIfNull(exercise);
        ArgumentException.ThrowIfNullOrWhiteSpace(childId);
        ArgumentException.ThrowIfNullOrWhiteSpace(assignedBy);

        if (!string.Equals(exercise.SpecialistId, assignedBy, StringComparison.Ordinal))
        {
            throw new ForbiddenException("Only the owner of an exercise can assign it.");
        }

        if (exercise.Status != ExerciseStatus.Published)
        {
            throw new ConflictException("Only published exercises can be assigned.");
        }

        return new Assignment
        {
            Id = Guid.CreateVersion7(),
            ExerciseId = exercise.Id,
            ChildId = childId,
            AssignedBy = assignedBy,
            AssignedAt = DateTimeOffset.UtcNow,
            Status = AssignmentStatus.Assigned
        };
    }

    /// <summary>
    /// Called when the child submits the exercise. This belongs to Member 4's flow (T4.2);
    /// it exists now so they do not have to edit this entity. Completing twice is a no-op.
    /// </summary>
    public void MarkCompleted()
    {
        if (Status == AssignmentStatus.Completed)
        {
            return;
        }

        Status = AssignmentStatus.Completed;
        CompletedAt = DateTimeOffset.UtcNow;
    }
}
