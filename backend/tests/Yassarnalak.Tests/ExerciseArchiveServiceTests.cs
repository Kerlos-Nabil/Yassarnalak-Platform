using Yassarnalak.Application.Features.Exercises.DTOs;
using Yassarnalak.Domain.Enums;
using Yassarnalak.Domain.Exceptions;

namespace Yassarnalak.Tests;

public class ExerciseArchiveServiceTests
{
    [Fact]
    public async Task ArchiveAsync_ArchivesOwnExercise_AndHidesItFromTheList()
    {
        await using var db = TestSupport.CreateDbContext();
        var service = TestSupport.CreateService(db);
        var created = await service.CreateDraftAsync("spec-1", TestSupport.CompleteDto());

        var archived = await service.ArchiveAsync("spec-1", created.Id);
        var list = await service.ListMineAsync("spec-1", new ExerciseListQuery());

        Assert.Equal(ExerciseStatus.Archived, archived.Status);
        Assert.Empty(list.Items);
    }

    [Fact]
    public async Task ArchiveAsync_CanStillBeListedWithTheArchivedFilter()
    {
        await using var db = TestSupport.CreateDbContext();
        var service = TestSupport.CreateService(db);
        var created = await service.CreateDraftAsync("spec-1", TestSupport.CompleteDto());
        await service.ArchiveAsync("spec-1", created.Id);

        var archived = await service.ListMineAsync(
            "spec-1",
            new ExerciseListQuery { Status = ExerciseStatus.Archived });

        Assert.Single(archived.Items);
        Assert.Equal(created.Id, archived.Items[0].Id);
    }

    [Fact]
    public async Task ArchiveAsync_Twice_IsANoOp()
    {
        await using var db = TestSupport.CreateDbContext();
        var service = TestSupport.CreateService(db);
        var created = await service.CreateDraftAsync("spec-1", TestSupport.CompleteDto());

        var first = await service.ArchiveAsync("spec-1", created.Id);
        var second = await service.ArchiveAsync("spec-1", created.Id);

        Assert.Equal(ExerciseStatus.Archived, second.Status);
        Assert.Equal(first.UpdatedAt, second.UpdatedAt);
    }

    [Fact]
    public async Task ArchiveAsync_ArchivesAPublishedExercise()
    {
        await using var db = TestSupport.CreateDbContext();
        var service = TestSupport.CreateService(db);
        var created = await service.CreateDraftAsync("spec-1", TestSupport.CompleteDto());
        await service.PublishAsync("spec-1", created.Id, TestSupport.Publish(AudioSource.None));

        var archived = await service.ArchiveAsync("spec-1", created.Id);

        Assert.Equal(ExerciseStatus.Archived, archived.Status);
    }

    [Fact]
    public async Task ArchivedExercise_IsStillReadable()
    {
        await using var db = TestSupport.CreateDbContext();
        var service = TestSupport.CreateService(db);
        var created = await service.CreateDraftAsync("spec-1", TestSupport.CompleteDto());
        await service.ArchiveAsync("spec-1", created.Id);

        var reloaded = await service.GetByIdAsync("spec-1", created.Id);

        Assert.Equal(ExerciseStatus.Archived, reloaded.Status);
        Assert.Equal(created.Title, reloaded.Title);
    }

    [Fact]
    public async Task ArchivedExercise_CannotBeUpdated()
    {
        await using var db = TestSupport.CreateDbContext();
        var service = TestSupport.CreateService(db);
        var created = await service.CreateDraftAsync("spec-1", TestSupport.CompleteDto());
        await service.ArchiveAsync("spec-1", created.Id);

        var update = new UpdateExerciseDto
        {
            TemplateId = "listen-choose",
            Title = "Edited afterwards"
        };

        await Assert.ThrowsAsync<ConflictException>(() =>
            service.UpdateAsync("spec-1", created.Id, update));
    }

    [Fact]
    public async Task ArchivedExercise_CannotBePublished()
    {
        await using var db = TestSupport.CreateDbContext();
        var service = TestSupport.CreateService(db);
        var created = await service.CreateDraftAsync("spec-1", TestSupport.CompleteDto());
        await service.ArchiveAsync("spec-1", created.Id);

        await Assert.ThrowsAsync<ConflictException>(() =>
            service.PublishAsync("spec-1", created.Id, TestSupport.Publish(AudioSource.None)));
    }

    [Fact]
    public async Task ArchiveAsync_ThrowsNotFound_ForAnotherSpecialist()
    {
        await using var db = TestSupport.CreateDbContext();
        var service = TestSupport.CreateService(db);
        var created = await service.CreateDraftAsync("spec-1", TestSupport.CompleteDto());

        await Assert.ThrowsAsync<NotFoundException>(() =>
            service.ArchiveAsync("spec-2", created.Id));
    }

    [Fact]
    public async Task ArchiveAsync_ThrowsNotFound_ForUnknownId()
    {
        await using var db = TestSupport.CreateDbContext();
        var service = TestSupport.CreateService(db);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            service.ArchiveAsync("spec-1", Guid.NewGuid()));
    }
}
