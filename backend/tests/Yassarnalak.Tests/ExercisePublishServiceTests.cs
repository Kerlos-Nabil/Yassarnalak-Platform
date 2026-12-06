using Microsoft.EntityFrameworkCore;
using Yassarnalak.Application.Features.Exercises;
using Yassarnalak.Application.Features.Exercises.DTOs;
using Yassarnalak.Domain.Entities;
using Yassarnalak.Domain.Enums;
using Yassarnalak.Domain.Exceptions;
using Yassarnalak.Infrastructure.Persistence.Context;

namespace Yassarnalak.Tests;

public class ExercisePublishServiceTests
{
    private static ApplicationDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var db = new ApplicationDbContext(options);

        db.ExerciseTemplates.Add(new ExerciseTemplate
        {
            Id = "listen-choose",
            Name = "Listen and choose",
            SkillArea = "reading",
            Description = "d",
            LayoutKey = "listen-choose",
            Fields = new List<TemplateField>
            {
                new() { key = "question", Label = "q", Required = true },
                new() { key = "audioText", Label = "a", Required = true },
                new() { key = "options", Label = "o", Required = true, Min = 2, Max = 4 }
            }
        });
        db.SaveChanges();

        return db;
    }

    private static List<ExerciseQuestionDto> ValidQuestions(int count = 5) =>
        Enumerable.Range(1, count)
            .Select(i => new ExerciseQuestionDto
            {
                Question = $"Question {i}",
                CorrectOptionId = "o1",
                Options = new List<ExerciseOptionDto>
                {
                    new() { Id = "o1", Text = "A" },
                    new() { Id = "o2", Text = "B" }
                }
            })
            .ToList();

    private static CreateExerciseDto CompleteDto() => new()
    {
        TemplateId = "listen-choose",
        Title = "Nature words",
        LearningDifficulty = LearningDifficulty.Dyslexia,
        SkillArea = "reading",
        Level = SkillLevel.Easy,
        AudioText = "word",
        PrivateNote = "secret note",
        Questions = ValidQuestions()
    };

    private static async Task SetStatusAsync(
        ApplicationDbContext db,
        Guid id,
        ExerciseStatus status)
    {
        var entity = await db.Exercises.SingleAsync(e => e.Id == id);
        db.Entry(entity).Property(e => e.Status).CurrentValue = status;
        await db.SaveChangesAsync();
    }

    private static PublishExerciseDto Publish(AudioSource source = AudioSource.None) =>
        new() { AudioSource = source };

    [Fact]
    public async Task PublishAsync_WithNoAudio_PublishesCompleteDraft()
    {
        await using var db = CreateDbContext();
        var service = TestSupport.CreateService(db);
        var created = await service.CreateDraftAsync("spec-1", CompleteDto());

        var published = await service.PublishAsync("spec-1", created.Id, Publish());

        Assert.Equal(ExerciseStatus.Published, published.Status);
        Assert.Equal(created.Id, published.Id);
        Assert.Equal(5, published.Questions.Count);
        Assert.True(published.UpdatedAt >= created.UpdatedAt);
    }

    [Fact]
    public async Task PublishAsync_Twice_IsANoOp()
    {
        await using var db = CreateDbContext();
        var service = TestSupport.CreateService(db);
        var created = await service.CreateDraftAsync("spec-1", CompleteDto());
        var request = Publish();

        var first = await service.PublishAsync("spec-1", created.Id, request);
        var second = await service.PublishAsync("spec-1", created.Id, request);

        Assert.Equal(ExerciseStatus.Published, second.Status);
        Assert.Equal(first.UpdatedAt, second.UpdatedAt);
    }

    [Fact]
    public async Task PublishAsync_Incomplete_ThrowsFieldErrors_AndStaysDraft()
    {
        await using var db = CreateDbContext();
        var service = TestSupport.CreateService(db);
        var created = await service.CreateDraftAsync(
            "spec-1",
            new CreateExerciseDto { TemplateId = "listen-choose", Title = "Incomplete" });

        var ex = await Assert.ThrowsAsync<ValidationException>(() =>
            service.PublishAsync("spec-1", created.Id, Publish()));

        Assert.Contains("learningDifficulty", ex.Errors!.Keys);
        Assert.Contains("level", ex.Errors.Keys);
        Assert.Contains("audioText", ex.Errors.Keys);
        Assert.Contains("questions", ex.Errors.Keys);
        Assert.Equal(
            ExerciseStatus.Draft,
            (await service.GetByIdAsync("spec-1", created.Id)).Status);
    }

    [Theory]
    [InlineData(AudioSource.Generate)]
    [InlineData(AudioSource.Upload)]
    public async Task PublishAsync_WithUnavailableAudioSource_StaysDraft(AudioSource source)
    {
        await using var db = CreateDbContext();
        var service = TestSupport.CreateService(db);
        var created = await service.CreateDraftAsync("spec-1", CompleteDto());

        var ex = await Assert.ThrowsAsync<DomainValidationException>(() =>
            service.PublishAsync("spec-1", created.Id, Publish(source)));

        Assert.Contains("not available yet", ex.Message);
        Assert.Equal(
            ExerciseStatus.Draft,
            (await service.GetByIdAsync("spec-1", created.Id)).Status);
    }

    [Fact]
    public async Task PublishAsync_OnArchived_ThrowsConflict()
    {
        await using var db = CreateDbContext();
        var service = TestSupport.CreateService(db);
        var created = await service.CreateDraftAsync("spec-1", CompleteDto());
        await SetStatusAsync(db, created.Id, ExerciseStatus.Archived);

        await Assert.ThrowsAsync<ConflictException>(() =>
            service.PublishAsync("spec-1", created.Id, Publish()));
    }

    [Fact]
    public async Task PublishAsync_ThrowsNotFound_ForAnotherSpecialist()
    {
        await using var db = CreateDbContext();
        var service = TestSupport.CreateService(db);
        var created = await service.CreateDraftAsync("spec-1", CompleteDto());

        await Assert.ThrowsAsync<NotFoundException>(() =>
            service.PublishAsync("spec-2", created.Id, Publish()));
    }

    [Fact]
    public async Task PublishAsync_ThrowsNotFound_ForUnknownId()
    {
        await using var db = CreateDbContext();
        var service = TestSupport.CreateService(db);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            service.PublishAsync("spec-1", Guid.NewGuid(), Publish()));
    }
}
