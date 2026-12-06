using Yassarnalak.Domain.Entities;
using Yassarnalak.Domain.Enums;
using Yassarnalak.Domain.Exceptions;

namespace Yassarnalak.Tests;

public class ExerciseArchiveDomainTests
{
    private static Exercise Draft() =>
        Exercise.CreateDraft(
            "spec-1",
            "listen-choose",
            "Nature words",
            LearningDifficulty.Dyslexia,
            "reading",
            SkillLevel.Easy,
            new[]
            {
                new ExerciseQuestion
                {
                    Question = "Q1",
                    CorrectOptionId = "o1",
                    Options = new List<ExerciseOption>
                    {
                        new() { Id = "o1", Text = "A" },
                        new() { Id = "o2", Text = "B" }
                    }
                }
            },
            "word",
            "secret note");

    [Fact]
    public void Archive_SetsArchived_AndIsIdempotent()
    {
        var exercise = Draft();

        exercise.Archive();
        var firstUpdate = exercise.UpdatedAt;
        exercise.Archive();

        Assert.Equal(ExerciseStatus.Archived, exercise.Status);
        Assert.Equal(firstUpdate, exercise.UpdatedAt);
    }

    [Fact]
    public void Archive_WorksOnPublishedExercises()
    {
        var exercise = Draft();
        exercise.MarkPublished();

        exercise.Archive();

        Assert.Equal(ExerciseStatus.Archived, exercise.Status);
    }

    [Fact]
    public void Archive_KeepsTheContentUntouched()
    {
        var exercise = Draft();

        exercise.Archive();

        Assert.Equal("Nature words", exercise.Title);
        Assert.Single(exercise.Questions);
        Assert.Equal("word", exercise.AudioText);
        Assert.Equal("secret note", exercise.PrivateNote);
    }

    [Fact]
    public void Archived_ExerciseCannotBeEdited()
    {
        var exercise = Draft();
        exercise.Archive();

        Assert.Throws<ConflictException>(() => exercise.EnsureEditable());
        Assert.Throws<ConflictException>(() => exercise.SetAudioFile("f-1"));
    }
}
