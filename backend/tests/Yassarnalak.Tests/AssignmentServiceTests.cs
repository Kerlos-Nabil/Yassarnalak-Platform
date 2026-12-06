using Yassarnalak.Application.Features.Assignments;
using Yassarnalak.Application.Features.Assignments.DTOs;
using Yassarnalak.Application.Features.Exercises.DTOs;
using Yassarnalak.Domain.Enums;
using Yassarnalak.Domain.Exceptions;
using Yassarnalak.Infrastructure.Persistence.Context;

namespace Yassarnalak.Tests;

public class AssignmentServiceTests
{
    private sealed record Setup(
        ApplicationDbContext Db,
        AssignmentService Assignments,
        FakeChildAccessChecker Access,
        Guid PublishedExerciseId);

    // spec-1 owns a published exercise and is linked to child-1 and child-2 (not child-3).
    private static async Task<Setup> CreateSetupAsync()
    {
        var db = TestSupport.CreateDbContext();
        var exercises = TestSupport.CreateService(db);
        var created = await exercises.CreateDraftAsync("spec-1", TestSupport.CompleteDto());
        await exercises.PublishAsync("spec-1", created.Id, TestSupport.Publish(AudioSource.None));

        var access = new FakeChildAccessChecker();
        access.Links.Add(("spec-1", "child-1"));
        access.Links.Add(("spec-1", "child-2"));
        access.Parents.Add(("parent-1", "child-1"));

        return new Setup(db, new AssignmentService(db, access), access, created.Id);
    }

    private static AssignExerciseDto Request(params string[] childIds) =>
        new() { ChildIds = childIds.ToList() };

    [Fact]
    public async Task AssignAsync_CreatesOneAssignmentPerLinkedChild()
    {
        var s = await CreateSetupAsync();
        await using var _ = s.Db;

        var result = await s.Assignments.AssignAsync("spec-1", s.PublishedExerciseId, Request("child-1", "child-2"));

        Assert.Equal(2, result.Count);
        Assert.All(result, a => Assert.Equal(AssignmentStatus.Assigned, a.Status));
        Assert.All(result, a => Assert.Equal("spec-1", s.Db.Assignments.Single(x => x.Id == a.AssignmentId).AssignedBy));
        Assert.Equal(2, s.Db.Assignments.Count());
    }

    [Fact]
    public async Task AssignAsync_WithAnUnlinkedChild_Throws403ListingIt_AndSavesNothing()
    {
        var s = await CreateSetupAsync();
        await using var _ = s.Db;

        var ex = await Assert.ThrowsAsync<ForbiddenException>(() =>
            s.Assignments.AssignAsync("spec-1", s.PublishedExerciseId, Request("child-1", "child-3")));

        Assert.Contains("child-3", ex.Message);
        Assert.DoesNotContain("child-1", ex.Message);
        Assert.Empty(s.Db.Assignments);
    }

    [Fact]
    public async Task AssignAsync_IgnoresDuplicatesAndBlankIds()
    {
        var s = await CreateSetupAsync();
        await using var _ = s.Db;

        var result = await s.Assignments.AssignAsync(
            "spec-1", s.PublishedExerciseId, Request("child-1", " child-1 ", "", "  "));

        Assert.Single(result);
    }

    [Fact]
    public async Task AssignAsync_WithNoChildren_ThrowsValidation()
    {
        var s = await CreateSetupAsync();
        await using var _ = s.Db;

        await Assert.ThrowsAsync<DomainValidationException>(() =>
            s.Assignments.AssignAsync("spec-1", s.PublishedExerciseId, Request("", "  ")));
    }

    [Fact]
    public async Task AssignAsync_WithMoreThanFiftyChildren_ThrowsValidation()
    {
        var s = await CreateSetupAsync();
        await using var _ = s.Db;
        var childIds = Enumerable.Range(1, 51).Select(i => $"child-{i}").ToArray();

        await Assert.ThrowsAsync<DomainValidationException>(() =>
            s.Assignments.AssignAsync("spec-1", s.PublishedExerciseId, Request(childIds)));

        Assert.Empty(s.Db.Assignments);
    }

    [Fact]
    public async Task AssignAsync_AgainLater_CreatesANewAssignment()
    {
        var s = await CreateSetupAsync();
        await using var _ = s.Db;

        await s.Assignments.AssignAsync("spec-1", s.PublishedExerciseId, Request("child-1"));
        await s.Assignments.AssignAsync("spec-1", s.PublishedExerciseId, Request("child-1"));

        Assert.Equal(2, s.Db.Assignments.Count());
    }

    [Fact]
    public async Task AssignAsync_ThrowsNotFound_ForAnotherSpecialistsExercise()
    {
        var s = await CreateSetupAsync();
        await using var _ = s.Db;

        await Assert.ThrowsAsync<NotFoundException>(() =>
            s.Assignments.AssignAsync("spec-2", s.PublishedExerciseId, Request("child-1")));
    }

    [Fact]
    public async Task AssignAsync_ForADraftOrArchivedExercise_ThrowsConflict()
    {
        var s = await CreateSetupAsync();
        await using var _ = s.Db;
        var exercises = TestSupport.CreateService(s.Db);
        var draft = await exercises.CreateDraftAsync("spec-1", TestSupport.CompleteDto("Draft"));
        await exercises.ArchiveAsync("spec-1", s.PublishedExerciseId);

        await Assert.ThrowsAsync<ConflictException>(() =>
            s.Assignments.AssignAsync("spec-1", draft.Id, Request("child-1")));

        await Assert.ThrowsAsync<ConflictException>(() =>
            s.Assignments.AssignAsync("spec-1", s.PublishedExerciseId, Request("child-1")));
    }

    // ---------- #48 child assignments ----------

    [Fact]
    public async Task GetForChildAsync_ParentOfTheChild_SeesTheAssignments()
    {
        var s = await CreateSetupAsync();
        await using var _ = s.Db;
        await s.Assignments.AssignAsync("spec-1", s.PublishedExerciseId, Request("child-1", "child-2"));

        var result = await s.Assignments.GetForChildAsync("parent-1", "Parent", "child-1", null);

        var item = Assert.Single(result);
        Assert.Equal("Nature words", item.Title);
        Assert.Equal(AssignmentStatus.Assigned, item.Status);
        Assert.Null(item.CompletedAt);
        Assert.Null(item.IsCorrect);
        Assert.Equal(s.PublishedExerciseId, item.ExerciseId);
    }

    [Fact]
    public async Task GetForChildAsync_ParentOfAnotherFamily_GetsNotFound()
    {
        var s = await CreateSetupAsync();
        await using var _ = s.Db;

        await Assert.ThrowsAsync<NotFoundException>(() =>
            s.Assignments.GetForChildAsync("parent-2", "Parent", "child-1", null));
    }

    [Fact]
    public async Task GetForChildAsync_LinkedSpecialist_Sees_ButAnUnlinkedOneGetsForbidden()
    {
        var s = await CreateSetupAsync();
        await using var _ = s.Db;
        await s.Assignments.AssignAsync("spec-1", s.PublishedExerciseId, Request("child-1"));

        var linked = await s.Assignments.GetForChildAsync("spec-1", "Specialist", "child-1", null);
        Assert.Single(linked);

        await Assert.ThrowsAsync<ForbiddenException>(() =>
            s.Assignments.GetForChildAsync("spec-9", "Specialist", "child-1", null));
    }

    [Fact]
    public async Task GetForChildAsync_LinkedDoctorSees_ButAnUnlinkedOneGetsForbidden()
    {
        var s = await CreateSetupAsync();
        await using var _ = s.Db;
        s.Access.Links.Add(("doctor-1", "child-1"));
        await s.Assignments.AssignAsync("spec-1", s.PublishedExerciseId, Request("child-1"));

        var linked = await s.Assignments.GetForChildAsync("doctor-1", "Doctor", "child-1", null);
        Assert.Single(linked);

        await Assert.ThrowsAsync<ForbiddenException>(() =>
            s.Assignments.GetForChildAsync("doctor-2", "Doctor", "child-1", null));
    }

    [Fact]
    public async Task GetForChildAsync_ChildRoleIsForbidden()
    {
        var s = await CreateSetupAsync();
        await using var _ = s.Db;

        await Assert.ThrowsAsync<ForbiddenException>(() =>
            s.Assignments.GetForChildAsync("child-1", "Child", "child-1", null));
    }

    [Fact]
    public async Task GetForChildAsync_FiltersByStatus()
    {
        var s = await CreateSetupAsync();
        await using var _ = s.Db;
        await s.Assignments.AssignAsync("spec-1", s.PublishedExerciseId, Request("child-1"));
        await s.Assignments.AssignAsync("spec-1", s.PublishedExerciseId, Request("child-1"));
        s.Db.Assignments.First().MarkCompleted();
        await s.Db.SaveChangesAsync();

        var completed = await s.Assignments.GetForChildAsync(
            "parent-1", "Parent", "child-1", AssignmentStatus.Completed);
        var open = await s.Assignments.GetForChildAsync(
            "parent-1", "Parent", "child-1", AssignmentStatus.Assigned);

        Assert.Single(completed);
        Assert.Single(open);
        Assert.NotNull(completed[0].CompletedAt);
        Assert.Null(open[0].CompletedAt);
    }

    [Fact]
    public async Task GetForChildAsync_ReturnsNewestFirst()
    {
        var s = await CreateSetupAsync();
        await using var _ = s.Db;
        await s.Assignments.AssignAsync("spec-1", s.PublishedExerciseId, Request("child-1"));
        var second = await s.Assignments.AssignAsync("spec-1", s.PublishedExerciseId, Request("child-1"));

        var result = await s.Assignments.GetForChildAsync("parent-1", "Parent", "child-1", null);

        Assert.Equal(2, result.Count);
        Assert.Equal(second[0].AssignmentId, result[0].AssignmentId);
    }

    [Fact]
    public async Task GetForChildAsync_ReturnsEmptyForAChildWithNoAssignments()
    {
        var s = await CreateSetupAsync();
        await using var _ = s.Db;

        var result = await s.Assignments.GetForChildAsync("parent-1", "Parent", "child-1", null);

        Assert.Empty(result);
    }
}
