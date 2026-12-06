using Microsoft.EntityFrameworkCore;
using Yassarnalak.Application.Features.Exercises.DTOs;
using Yassarnalak.Domain.Enums;
using Yassarnalak.Domain.Exceptions;
using Yassarnalak.Infrastructure.Persistence.Context;

namespace Yassarnalak.Tests;

public class ExerciseDuplicateServiceTests
{
    private static async Task SetStatusAsync(
        ApplicationDbContext db,
        Guid id,
        ExerciseStatus status)
    {
        var entity = await db.Exercises.SingleAsync(e => e.Id == id);
        db.Entry(entity).Property(e => e.Status).CurrentValue = status;
        await db.SaveChangesAsync();
    }

    [Fact]
    public async Task DuplicateAsync_CreatesADraftCopy_ForTheOwner()
    {
        await using var db = TestSupport.CreateDbContext();
        var service = TestSupport.CreateService(db);
        var created = await service.CreateDraftAsync("spec-1", TestSupport.CompleteDto());
        await service.PublishAsync("spec-1", created.Id, TestSupport.Publish(AudioSource.None));

        var copy = await service.DuplicateAsync("spec-1", created.Id);

        Assert.NotEqual(created.Id, copy.Id);
        Assert.Equal(ExerciseStatus.Draft, copy.Status);
        Assert.EndsWith("(نسخة)", copy.Title);
        Assert.Equal(5, copy.Questions.Count);
        Assert.Equal(2, (await service.ListMineAsync("spec-1", new ExerciseListQuery())).TotalCount);
    }

    [Fact]
    public async Task DuplicateAsync_WorksOnAnArchivedExercise()
    {
        await using var db = TestSupport.CreateDbContext();
        var service = TestSupport.CreateService(db);
        var created = await service.CreateDraftAsync("spec-1", TestSupport.CompleteDto());
        await SetStatusAsync(db, created.Id, ExerciseStatus.Archived);

        var copy = await service.DuplicateAsync("spec-1", created.Id);

        Assert.Equal(ExerciseStatus.Draft, copy.Status);
        Assert.StartsWith("Nature words", copy.Title);
    }

    [Fact]
    public async Task DuplicateAsync_DoesNotShareTheAudioReference()
    {
        await using var db = TestSupport.CreateDbContext();
        var service = TestSupport.CreateService(db);
        var created = await service.CreateDraftAsync("spec-1", TestSupport.CompleteDto());
        await service.UploadAudioAsync("spec-1", created.Id, TestSupport.Upload(TestSupport.Mp3Bytes()));

        var copy = await service.DuplicateAsync("spec-1", created.Id);

        Assert.Null(copy.AudioFileId);
        Assert.NotNull((await service.GetByIdAsync("spec-1", created.Id)).AudioFileId);
    }

    [Fact]
    public async Task DuplicateAsync_ThrowsNotFound_ForAnotherSpecialist()
    {
        await using var db = TestSupport.CreateDbContext();
        var service = TestSupport.CreateService(db);
        var created = await service.CreateDraftAsync("spec-1", TestSupport.CompleteDto());

        await Assert.ThrowsAsync<NotFoundException>(() =>
            service.DuplicateAsync("spec-2", created.Id));
    }

    [Fact]
    public async Task DuplicateAsync_ThrowsNotFound_ForUnknownId()
    {
        await using var db = TestSupport.CreateDbContext();
        var service = TestSupport.CreateService(db);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            service.DuplicateAsync("spec-1", Guid.NewGuid()));
    }
}
