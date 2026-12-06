using Microsoft.EntityFrameworkCore;
using Yassarnalak.Application.Features.Exercises;
using Yassarnalak.Application.Features.Exercises.DTOs;
using Yassarnalak.Domain.Entities;
using Yassarnalak.Domain.Enums;
using Yassarnalak.Domain.Exceptions;
using Yassarnalak.Infrastructure.Persistence.Context;

namespace Yassarnalak.Tests;

public class ExerciseGetByIdTests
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
                new() { key = "question", Label = "q", Required = true }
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
    public async Task GetByIdAsync_ReturnsTheFullExercise_ForTheOwner()
    {
        await using var db = CreateDbContext();
        var service = TestSupport.CreateService(db);
        var created = await service.CreateDraftAsync("spec-1", CompleteDto());

        var result = await service.GetByIdAsync("spec-1", created.Id);

        Assert.Equal(created.Id, result.Id);
        Assert.Equal("Nature words", result.Title);
        Assert.Equal("secret note", result.PrivateNote);
        Assert.Equal("شَمْس", result.AudioText);
        Assert.Single(result.Questions);
        Assert.Equal("o1", result.Questions[0].CorrectOptionId);
        Assert.Equal(2, result.Questions[0].Options.Count);
    }

    [Fact]
    public async Task GetByIdAsync_ThrowsNotFound_ForAnotherSpecialistsExercise()
    {
        await using var db = CreateDbContext();
        var service = TestSupport.CreateService(db);
        var created = await service.CreateDraftAsync("spec-1", CompleteDto());

        await Assert.ThrowsAsync<NotFoundException>(() =>
            service.GetByIdAsync("spec-2", created.Id));
    }

    [Fact]
    public async Task GetByIdAsync_ThrowsNotFound_ForUnknownId()
    {
        await using var db = CreateDbContext();
        var service = TestSupport.CreateService(db);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            service.GetByIdAsync("spec-1", Guid.NewGuid()));
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsArchivedExercise_ForTheOwner()
    {
        await using var db = CreateDbContext();
        var service = TestSupport.CreateService(db);
        var created = await service.CreateDraftAsync("spec-1", CompleteDto());

        var entity = await db.Exercises.SingleAsync(e => e.Id == created.Id);
        db.Entry(entity).Property(e => e.Status).CurrentValue = ExerciseStatus.Archived;
        await db.SaveChangesAsync();

        var result = await service.GetByIdAsync("spec-1", created.Id);

        Assert.Equal(ExerciseStatus.Archived, result.Status);
    }
}
