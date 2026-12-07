using Microsoft.EntityFrameworkCore;
using Yassarnalak.Application.Features.Exercises;
using Yassarnalak.Application.Features.Exercises.DTOs;
using Yassarnalak.Domain.Entities;
using Yassarnalak.Domain.Enums;
using Yassarnalak.Infrastructure.Persistence.Context;

namespace Yassarnalak.Tests;

public class ExerciseListTests
{
    private static ApplicationDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }

    private static Exercise AddExercise(
        ApplicationDbContext db,
        string specialistId,
        string title,
        ExerciseStatus status = ExerciseStatus.Draft,
        string? skillArea = "reading",
        SkillLevel? level = SkillLevel.Easy,
        DateTimeOffset? updatedAt = null)
    {
        var exercise = Exercise.CreateDraft(
            specialistId: specialistId,
            templateId: "listen-choose",
            title: title,
            learningDifficulty: null,
            skillArea: skillArea,
            level: level,
            questions: null,
            audioText: null,
            privateNote: null);

        db.Exercises.Add(exercise);
        db.Entry(exercise).Property(e => e.Status).CurrentValue = status;
        if (updatedAt.HasValue)
        {
            db.Entry(exercise).Property(e => e.UpdatedAt).CurrentValue = updatedAt.Value;
        }

        return exercise;
    }

    [Fact]
    public async Task ListMineAsync_ReturnsOnlyOwnExercises_AndHidesArchivedByDefault()
    {
        await using var db = CreateDbContext();
        AddExercise(db, "spec-1", "My Draft", ExerciseStatus.Draft);
        AddExercise(db, "spec-1", "My Published", ExerciseStatus.Published);
        AddExercise(db, "spec-1", "My Archived", ExerciseStatus.Archived);
        AddExercise(db, "spec-2", "Other Specialist Draft", ExerciseStatus.Draft);
        await db.SaveChangesAsync();

        var service = TestSupport.CreateService(db);

        var result = await service.ListMineAsync("spec-1", new ExerciseListQuery());

        Assert.Equal(2, result.TotalCount);
        Assert.Equal(2, result.Items.Count);
        Assert.All(result.Items, item => Assert.DoesNotContain("Other", item.Title));
        Assert.DoesNotContain(result.Items, item => item.Status == ExerciseStatus.Archived);
    }

    [Fact]
    public async Task ListMineAsync_ReturnsArchived_WhenStatusIsArchived()
    {
        await using var db = CreateDbContext();
        AddExercise(db, "spec-1", "My Draft", ExerciseStatus.Draft);
        AddExercise(db, "spec-1", "My Archived", ExerciseStatus.Archived);
        await db.SaveChangesAsync();

        var service = TestSupport.CreateService(db);

        var result = await service.ListMineAsync(
            "spec-1",
            new ExerciseListQuery { Status = ExerciseStatus.Archived });

        Assert.Equal(1, result.TotalCount);
        Assert.Single(result.Items);
        Assert.Equal("My Archived", result.Items[0].Title);
    }

    [Fact]
    public async Task ListMineAsync_AppliesSkillAreaLevelAndSearchFilters()
    {
        await using var db = CreateDbContext();
        AddExercise(db, "spec-1", "Nature words", ExerciseStatus.Draft, "reading", SkillLevel.Easy);
        AddExercise(db, "spec-1", "Nature sounds", ExerciseStatus.Draft, "listening", SkillLevel.Easy);
        AddExercise(db, "spec-1", "Space words", ExerciseStatus.Draft, "reading", SkillLevel.Hard);
        await db.SaveChangesAsync();

        var service = TestSupport.CreateService(db);

        var result = await service.ListMineAsync("spec-1", new ExerciseListQuery
        {
            SkillArea = " reading ",
            Level = SkillLevel.Easy,
            Search = " Nature "
        });

        Assert.Equal(1, result.TotalCount);
        Assert.Single(result.Items);
        Assert.Equal("Nature words", result.Items[0].Title);
    }

    [Fact]
    public async Task ListMineAsync_ClampsPageAndPageSize_AndPaginatesCorrectly()
    {
        await using var db = CreateDbContext();
        var baseTime = DateTimeOffset.UtcNow;
        for (int i = 1; i <= 15; i++)
        {
            AddExercise(db, "spec-1", $"Exercise {i}", updatedAt: baseTime.AddMinutes(i));
        }
        await db.SaveChangesAsync();

        var service = TestSupport.CreateService(db);

        // Page <= 0 clamps to 1; PageSize > 50 clamps to 50
        var clamped = await service.ListMineAsync("spec-1", new ExerciseListQuery { Page = 0, PageSize = 100 });
        Assert.Equal(1, clamped.Page);
        Assert.Equal(50, clamped.PageSize);
        Assert.Equal(15, clamped.TotalCount);
        Assert.Equal(15, clamped.Items.Count);

        // Page 2 with PageSize 12 returns remaining 3 items
        var page2 = await service.ListMineAsync("spec-1", new ExerciseListQuery { Page = 2, PageSize = 12 });
        Assert.Equal(2, page2.Page);
        Assert.Equal(12, page2.PageSize);
        Assert.Equal(15, page2.TotalCount);
        Assert.Equal(3, page2.Items.Count);
    }
}
