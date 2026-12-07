using Microsoft.EntityFrameworkCore;
using Yassarnalak.Application.Features.Exercises;
using Yassarnalak.Application.Features.Exercises.DTOs;
using Yassarnalak.Domain.Entities;
using Yassarnalak.Domain.Enums;
using Yassarnalak.Domain.Exceptions;
using Yassarnalak.Infrastructure.Persistence.Context;

namespace Yassarnalak.Tests;

public class ExerciseUpdateTests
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
        AudioText = "شَمْس",
        PrivateNote = "secret note",
        Questions = ValidQuestions()
    };

    private static UpdateExerciseDto ToUpdate(CreateExerciseDto dto) => new()
    {
        TemplateId = dto.TemplateId,
        Title = dto.Title,
        LearningDifficulty = dto.LearningDifficulty,
        SkillArea = dto.SkillArea,
        Level = dto.Level,
        AudioText = dto.AudioText,
        PrivateNote = dto.PrivateNote,
        Questions = dto.Questions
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

    [Fact]
    public async Task UpdateAsync_OnDraft_IsLenient()
    {
        await using var db = CreateDbContext();
        var service = TestSupport.CreateService(db);
        var created = await service.CreateDraftAsync(
            "spec-1",
            new CreateExerciseDto { TemplateId = "listen-choose", Title = "Incomplete" });

        var dto = ToUpdate(CompleteDto());
        dto.Title = "Renamed draft";
        dto.LearningDifficulty = null;
        dto.Level = null;
        dto.Questions = null;

        var updated = await service.UpdateAsync("spec-1", created.Id, dto);

        Assert.Equal("Renamed draft", updated.Title);
        Assert.Empty(updated.Questions);
        Assert.Equal(ExerciseStatus.Draft, updated.Status);
    }

    [Fact]
    public async Task UpdateAsync_OnDraft_ReplacesAndPersistsQuestions()
    {
        await using var db = CreateDbContext();
        var service = TestSupport.CreateService(db);
        var created = await service.CreateDraftAsync("spec-1", CompleteDto());

        var dto = ToUpdate(CompleteDto());
        dto.Questions = ValidQuestions(2);

        await service.UpdateAsync("spec-1", created.Id, dto);

        // Force a fresh read from the store to prove SaveChanges persisted the JSON collection.
        db.ChangeTracker.Clear();
        var stored = await service.GetByIdAsync("spec-1", created.Id);

        // The in-memory provider does not preserve the JSON array order when the
        // owned collection is replaced, so assert on content, not on index.
        Assert.Equal(2, stored.Questions.Count);
        var second = stored.Questions.Single(q => q.Question == "Question 2");
        Assert.Equal("o1", second.CorrectOptionId);
        Assert.Equal(2, second.Options.Count);
    }

    [Fact]
    public async Task UpdateAsync_ChangesTitle_ForOwner()
    {
        await using var db = CreateDbContext();
        var service = TestSupport.CreateService(db);
        var created = await service.CreateDraftAsync("spec-1", CompleteDto());

        var dto = ToUpdate(CompleteDto());
        dto.Title = "New title";

        var updated = await service.UpdateAsync("spec-1", created.Id, dto);

        Assert.Equal("New title", updated.Title);
        Assert.Equal("New title", (await service.GetByIdAsync("spec-1", created.Id)).Title);
    }

    [Fact]
    public async Task UpdateAsync_RejectsWhitespaceTitle()
    {
        await using var db = CreateDbContext();
        var service = TestSupport.CreateService(db);
        var created = await service.CreateDraftAsync("spec-1", CompleteDto());

        var dto = ToUpdate(CompleteDto());
        dto.Title = "   ";

        await Assert.ThrowsAsync<DomainValidationException>(() =>
            service.UpdateAsync("spec-1", created.Id, dto));
    }

    [Fact]
    public async Task UpdateAsync_RejectsMoreThanFiveQuestions()
    {
        await using var db = CreateDbContext();
        var service = TestSupport.CreateService(db);
        var created = await service.CreateDraftAsync("spec-1", CompleteDto());

        var dto = ToUpdate(CompleteDto());
        dto.Questions = ValidQuestions(6);

        await Assert.ThrowsAsync<DomainValidationException>(() =>
            service.UpdateAsync("spec-1", created.Id, dto));
    }

    [Fact]
    public async Task UpdateAsync_RejectsTemplateChange()
    {
        await using var db = CreateDbContext();
        var service = TestSupport.CreateService(db);
        var created = await service.CreateDraftAsync("spec-1", CompleteDto());

        var dto = ToUpdate(CompleteDto());
        dto.TemplateId = "spelling";

        await Assert.ThrowsAsync<DomainValidationException>(() =>
            service.UpdateAsync("spec-1", created.Id, dto));
    }

    [Fact]
    public async Task UpdateAsync_OnPublished_RejectsIncompleteContent_AndKeepsOldContent()
    {
        await using var db = CreateDbContext();
        var service = TestSupport.CreateService(db);
        var created = await service.CreateDraftAsync("spec-1", CompleteDto());
        await SetStatusAsync(db, created.Id, ExerciseStatus.Published);

        var dto = ToUpdate(CompleteDto());
        dto.Title = "Half-finished edit";
        dto.Level = null;
        dto.Questions = null;

        var ex = await Assert.ThrowsAsync<ValidationException>(() =>
            service.UpdateAsync("spec-1", created.Id, dto));

        Assert.Contains("level", ex.Errors!.Keys);
        Assert.Contains("questions", ex.Errors.Keys);

        db.ChangeTracker.Clear();
        var stored = await service.GetByIdAsync("spec-1", created.Id);
        Assert.Equal("Nature words", stored.Title);
        Assert.Equal(5, stored.Questions.Count);
        Assert.Equal(ExerciseStatus.Published, stored.Status);
    }

    [Fact]
    public async Task UpdateAsync_OnPublished_AcceptsCompleteContent()
    {
        await using var db = CreateDbContext();
        var service = TestSupport.CreateService(db);
        var created = await service.CreateDraftAsync("spec-1", CompleteDto());
        await SetStatusAsync(db, created.Id, ExerciseStatus.Published);

        var dto = ToUpdate(CompleteDto());
        dto.Title = "Edited after publish";
        dto.Level = SkillLevel.Hard;

        var updated = await service.UpdateAsync("spec-1", created.Id, dto);

        Assert.Equal("Edited after publish", updated.Title);
        Assert.Equal(SkillLevel.Hard, updated.Level);
        Assert.Equal(ExerciseStatus.Published, updated.Status);
    }

    [Fact]
    public async Task UpdateAsync_OnArchived_ThrowsConflict()
    {
        await using var db = CreateDbContext();
        var service = TestSupport.CreateService(db);
        var created = await service.CreateDraftAsync("spec-1", CompleteDto());
        await SetStatusAsync(db, created.Id, ExerciseStatus.Archived);

        await Assert.ThrowsAsync<ConflictException>(() =>
            service.UpdateAsync("spec-1", created.Id, ToUpdate(CompleteDto())));
    }

    [Fact]
    public async Task UpdateAsync_ThrowsNotFound_ForAnotherSpecialist()
    {
        await using var db = CreateDbContext();
        var service = TestSupport.CreateService(db);
        var created = await service.CreateDraftAsync("spec-1", CompleteDto());

        await Assert.ThrowsAsync<NotFoundException>(() =>
            service.UpdateAsync("spec-2", created.Id, ToUpdate(CompleteDto())));
    }

    [Fact]
    public async Task UpdateAsync_ThrowsNotFound_ForUnknownId()
    {
        await using var db = CreateDbContext();
        var service = TestSupport.CreateService(db);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            service.UpdateAsync("spec-1", Guid.NewGuid(), ToUpdate(CompleteDto())));
    }
}
