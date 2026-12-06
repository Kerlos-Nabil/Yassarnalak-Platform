using Microsoft.EntityFrameworkCore;
using Yassarnalak.Application.Features.Exercises.DTOs;
using Yassarnalak.Domain.Enums;
using Yassarnalak.Domain.Exceptions;
using Yassarnalak.Infrastructure.Persistence.Context;

namespace Yassarnalak.Tests;

public class ExerciseAudioUploadTests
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
    public async Task UploadAudioAsync_StoresTheFile_AndSavesTheReference()
    {
        await using var db = TestSupport.CreateDbContext();
        var storage = new FakeFileStorageService();
        var service = TestSupport.CreateService(db, storage);
        var created = await service.CreateDraftAsync("spec-1", TestSupport.CompleteDto());

        var result = await service.UploadAudioAsync(
            "spec-1", created.Id, TestSupport.Upload(TestSupport.Mp3Bytes()));

        Assert.Contains(result.AudioFileId, storage.Files.Keys);
        Assert.Equal(result.AudioFileId, (await service.GetByIdAsync("spec-1", created.Id)).AudioFileId);
    }

    [Fact]
    public async Task UploadAudioAsync_WorksOnAPublishedExercise()
    {
        await using var db = TestSupport.CreateDbContext();
        var service = TestSupport.CreateService(db);
        var created = await service.CreateDraftAsync("spec-1", TestSupport.CompleteDto());
        await service.PublishAsync("spec-1", created.Id, TestSupport.Publish(AudioSource.None));

        var result = await service.UploadAudioAsync(
            "spec-1", created.Id, TestSupport.Upload(TestSupport.Mp3Bytes()));

        var reloaded = await service.GetByIdAsync("spec-1", created.Id);
        Assert.Equal(ExerciseStatus.Published, reloaded.Status);
        Assert.Equal(result.AudioFileId, reloaded.AudioFileId);
    }

    [Fact]
    public async Task UploadAudioAsync_ReplacesAndDeletesThePreviousFile()
    {
        await using var db = TestSupport.CreateDbContext();
        var storage = new FakeFileStorageService();
        var service = TestSupport.CreateService(db, storage);
        var created = await service.CreateDraftAsync("spec-1", TestSupport.CompleteDto());

        var first = await service.UploadAudioAsync(
            "spec-1", created.Id, TestSupport.Upload(TestSupport.Mp3Bytes()));
        var second = await service.UploadAudioAsync(
            "spec-1", created.Id, TestSupport.Upload(TestSupport.Mp3Bytes()));

        Assert.NotEqual(first.AudioFileId, second.AudioFileId);
        Assert.DoesNotContain(first.AudioFileId, storage.Files.Keys);
        Assert.Contains(second.AudioFileId, storage.Files.Keys);
    }

    [Theory]
    [InlineData("notes.txt", "text/plain")]            // wrong extension and type
    [InlineData("recording.mp3", "text/plain")]        // right extension, wrong content type
    public async Task UploadAudioAsync_RejectsWrongTypes_AndStoresNothing(string fileName, string contentType)
    {
        await using var db = TestSupport.CreateDbContext();
        var storage = new FakeFileStorageService();
        var service = TestSupport.CreateService(db, storage);
        var created = await service.CreateDraftAsync("spec-1", TestSupport.CompleteDto());

        await Assert.ThrowsAsync<DomainValidationException>(() =>
            service.UploadAudioAsync(
                "spec-1",
                created.Id,
                TestSupport.Upload(TestSupport.Mp3Bytes(), fileName, contentType)));

        Assert.Empty(storage.Files);
    }

    [Fact]
    public async Task UploadAudioAsync_RejectsAFileWhoseContentDoesNotMatchItsExtension()
    {
        await using var db = TestSupport.CreateDbContext();
        var storage = new FakeFileStorageService();
        var service = TestSupport.CreateService(db, storage);
        var created = await service.CreateDraftAsync("spec-1", TestSupport.CompleteDto());
        var notAnMp3 = System.Text.Encoding.UTF8.GetBytes("this is plain text renamed to mp3");

        await Assert.ThrowsAsync<DomainValidationException>(() =>
            service.UploadAudioAsync("spec-1", created.Id, TestSupport.Upload(notAnMp3)));

        Assert.Empty(storage.Files);
    }

    [Fact]
    public async Task UploadAudioAsync_RejectsEmptyAndOversizedFiles()
    {
        await using var db = TestSupport.CreateDbContext();
        var service = TestSupport.CreateService(db);
        var created = await service.CreateDraftAsync("spec-1", TestSupport.CompleteDto());

        await Assert.ThrowsAsync<DomainValidationException>(() =>
            service.UploadAudioAsync("spec-1", created.Id, TestSupport.Upload(Array.Empty<byte>())));

        await Assert.ThrowsAsync<DomainValidationException>(() =>
            service.UploadAudioAsync(
                "spec-1",
                created.Id,
                TestSupport.Upload(TestSupport.Mp3Bytes(5 * 1024 * 1024 + 1))));
    }

    [Fact]
    public async Task UploadAudioAsync_ThrowsNotFound_ForAnotherSpecialist()
    {
        await using var db = TestSupport.CreateDbContext();
        var service = TestSupport.CreateService(db);
        var created = await service.CreateDraftAsync("spec-1", TestSupport.CompleteDto());

        await Assert.ThrowsAsync<NotFoundException>(() =>
            service.UploadAudioAsync("spec-2", created.Id, TestSupport.Upload(TestSupport.Mp3Bytes())));
    }

    [Fact]
    public async Task UploadAudioAsync_OnArchivedExercise_ThrowsConflict_AndStoresNothing()
    {
        await using var db = TestSupport.CreateDbContext();
        var storage = new FakeFileStorageService();
        var service = TestSupport.CreateService(db, storage);
        var created = await service.CreateDraftAsync("spec-1", TestSupport.CompleteDto());
        await SetStatusAsync(db, created.Id, ExerciseStatus.Archived);

        await Assert.ThrowsAsync<ConflictException>(() =>
            service.UploadAudioAsync("spec-1", created.Id, TestSupport.Upload(TestSupport.Mp3Bytes())));

        Assert.Empty(storage.Files);
    }
}
