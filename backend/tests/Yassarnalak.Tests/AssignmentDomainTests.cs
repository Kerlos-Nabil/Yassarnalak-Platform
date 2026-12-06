using Yassarnalak.Domain.Entities;
using Yassarnalak.Domain.Enums;
using Yassarnalak.Domain.Exceptions;

namespace Yassarnalak.Tests;

public class AssignmentDomainTests
{
    private static Exercise Draft() =>
        Exercise.CreateDraft("spec-1", "listen-choose", "Title", null, null, null, null, null, null);

    private static Exercise Published()
    {
        var exercise = Draft();
        exercise.MarkPublished();
        return exercise;
    }

    [Fact]
    public void Create_ForAPublishedExercise_StartsAsAssigned()
    {
        var exercise = Published();

        var assignment = Assignment.Create(exercise, "child-1", "spec-1");

        Assert.Equal(exercise.Id, assignment.ExerciseId);
        Assert.Equal("child-1", assignment.ChildId);
        Assert.Equal("spec-1", assignment.AssignedBy);
        Assert.Equal(AssignmentStatus.Assigned, assignment.Status);
        Assert.Null(assignment.CompletedAt);
    }

    [Fact]
    public void Create_ForADraft_ThrowsConflict()
    {
        Assert.Throws<ConflictException>(() => Assignment.Create(Draft(), "child-1", "spec-1"));
    }

    [Fact]
    public void Create_ForAnArchivedExercise_ThrowsConflict()
    {
        var exercise = Published();
        exercise.Archive();

        Assert.Throws<ConflictException>(() => Assignment.Create(exercise, "child-1", "spec-1"));
    }

    [Fact]
    public void Create_ByAnotherSpecialist_ThrowsForbidden()
    {
        Assert.Throws<ForbiddenException>(() => Assignment.Create(Published(), "child-1", "spec-2"));
    }

    [Fact]
    public void MarkCompleted_SetsCompletedAt_AndIsIdempotent()
    {
        var assignment = Assignment.Create(Published(), "child-1", "spec-1");

        assignment.MarkCompleted();
        var firstCompletedAt = assignment.CompletedAt;
        assignment.MarkCompleted();

        Assert.Equal(AssignmentStatus.Completed, assignment.Status);
        Assert.NotNull(firstCompletedAt);
        Assert.Equal(firstCompletedAt, assignment.CompletedAt);
    }
}
