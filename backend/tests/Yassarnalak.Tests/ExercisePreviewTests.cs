using Microsoft.EntityFrameworkCore;
using Yassarnalak.Application.Features.Exercises;
using Yassarnalak.Application.Features.Exercises.DTOs;
using Yassarnalak.Domain.Entities;
using Yassarnalak.Domain.Enums;
using Yassarnalak.Domain.Exceptions;
using Yassarnalak.Infrastructure.Persistence.Context;

namespace Yassarnalak.Tests;

public class ExercisePreviewTests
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

    private static CreateExerciseDto CompleteDto() => new()
    {
        TemplateId = "listen-choose",
        Title = "Nature words",
        LearningDifficulty = LearningDifficulty.Dyslexia,
        SkillArea = "reading",
        Level = SkillLevel.Easy,
        AudioText = "شَمْس",
        PrivateNote = "secret note",
        Questions = new List<ExerciseQuestionDto>
        {
            new()
            {
                Question = "Q1",
                CorrectOptionId = "o1",
                Options = new List<ExerciseOptionDto>
                {
                    new() { Id = "o1", Text = "A" },
                    new() { Id = "o2", Text = "B" }
                }
            }
        }
    };

    [Fact]
    public async Task GetPreviewAsync_ReturnsTheChildView_PlusTheCorrectAnswer()
    {
        await using var db = CreateDbContext();
        var service = TestSupport.CreateService(db);
        var created = await service.CreateDraftAsync("spec-1", CompleteDto());

        var preview = await service.GetPreviewAsync("spec-1", created.Id);

        Assert.Equal(created.Id, preview.Id);
        Assert.Equal("listen-choose", preview.TemplateId);
        Assert.Equal("listen-choose", preview.LayoutKey);
        Assert.Equal("Nature words", preview.Title);
        Assert.Equal(SkillLevel.Easy, preview.Level);
        Assert.Equal(ExerciseStatus.Draft, preview.Status);

        var question = Assert.Single(preview.Questions);
        Assert.Equal("Q1", question.Question);
        Assert.Equal("o1", question.CorrectOptionId);
        Assert.Equal(2, question.Options.Count);
    }

    [Fact]
    public async Task GetPreviewAsync_ReturnsNullAudioUrl_UntilAudioExists()
    {
        await using var db = CreateDbContext();
        var service = TestSupport.CreateService(db);
        var created = await service.CreateDraftAsync("spec-1", CompleteDto());

        var preview = await service.GetPreviewAsync("spec-1", created.Id);

        Assert.Null(preview.AudioUrl);
    }

    [Fact]
    public async Task GetPreviewAsync_WorksForAnIncompleteDraft()
    {
        await using var db = CreateDbContext();
        var service = TestSupport.CreateService(db);
        var created = await service.CreateDraftAsync(
            "spec-1",
            new CreateExerciseDto { TemplateId = "listen-choose", Title = "Incomplete" });

        var preview = await service.GetPreviewAsync("spec-1", created.Id);

        Assert.Equal("Incomplete", preview.Title);
        Assert.Empty(preview.Questions);
        Assert.Null(preview.AudioUrl);
    }

    [Fact]
    public async Task GetPreviewAsync_ThrowsNotFound_ForAnotherSpecialistsExercise()
    {
        await using var db = CreateDbContext();
        var service = TestSupport.CreateService(db);
        var created = await service.CreateDraftAsync("spec-1", CompleteDto());

        await Assert.ThrowsAsync<NotFoundException>(() =>
            service.GetPreviewAsync("spec-2", created.Id));
    }

    [Fact]
    public async Task GetPreviewAsync_ThrowsNotFound_ForUnknownId()
    {
        await using var db = CreateDbContext();
        var service = TestSupport.CreateService(db);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            service.GetPreviewAsync("spec-1", Guid.NewGuid()));
    }

    [Fact]
    public void PreviewDto_DoesNotExposePrivateNoteOrAudioText()
    {
        // #42 is "the child's view": specialist-only fields must not leak into the contract.
        var properties = typeof(ExercisePreviewDto).GetProperties().Select(p => p.Name).ToList();

        Assert.DoesNotContain("PrivateNote", properties);
        Assert.DoesNotContain("AudioText", properties);
    }
}
