using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Yassarnalak.Application.Features.Exercises;
using Yassarnalak.Application.Features.Exercises.DTOs;
using Yassarnalak.Domain.Entities;
using Yassarnalak.Domain.Enums;
using Yassarnalak.Infrastructure.Persistence.Context;

namespace Yassarnalak.Tests;

internal static class TestSupport
{
    /// <summary>An in-memory database that already contains the listen-choose template.</summary>
    public static ApplicationDbContext CreateDbContext()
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

    public static ExerciseService CreateService(
        ApplicationDbContext db,
        FakeFileStorageService? storage = null) =>
        new(
            db,
            storage ?? new FakeFileStorageService(),
            NullLogger<ExerciseService>.Instance);

    /// <summary>A body that passes every strict publish check.</summary>
    public static CreateExerciseDto CompleteDto(string title = "Nature words") => new()
    {
        TemplateId = "listen-choose",
        Title = title,
        LearningDifficulty = LearningDifficulty.Dyslexia,
        SkillArea = "reading",
        Level = SkillLevel.Easy,
        AudioText = "word",
        PrivateNote = "secret note",
        Questions = Enumerable.Range(1, 5)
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
            .ToList()
    };

    public static PublishExerciseDto Publish(AudioSource source) => new() { AudioSource = source };

    /// <summary>Bytes that start like a real mp3 (ID3 tag), padded to the requested size.</summary>
    public static byte[] Mp3Bytes(int length = 64)
    {
        var bytes = new byte[length];
        bytes[0] = (byte)'I';
        bytes[1] = (byte)'D';
        bytes[2] = (byte)'3';
        return bytes;
    }

    public static AudioUploadDto Upload(
        byte[] bytes,
        string fileName = "recording.mp3",
        string contentType = "audio/mpeg") => new()
    {
        Content = new MemoryStream(bytes),
        FileName = fileName,
        ContentType = contentType
    };
}
