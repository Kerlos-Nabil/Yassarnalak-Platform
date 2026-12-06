using Yassarnalak.Domain.Entities;
using Yassarnalak.Domain.Enums;

namespace Yassarnalak.Tests;

public class ExerciseDuplicateDomainTests
{
    private static Exercise Draft(string title = "Nature words") =>
        Exercise.CreateDraft(
            "spec-1",
            "listen-choose",
            title,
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
    public void DuplicateAsDraft_CreatesANewDraftWithSuffix()
    {
        var original = Draft();
        original.MarkPublished();

        var copy = original.DuplicateAsDraft();

        Assert.NotEqual(original.Id, copy.Id);
        Assert.Equal(ExerciseStatus.Draft, copy.Status);
        Assert.Equal("Nature words (نسخة)", copy.Title);
        Assert.Equal(original.SpecialistId, copy.SpecialistId);
        Assert.Equal(original.TemplateId, copy.TemplateId);
        Assert.Equal(original.AudioText, copy.AudioText);
        Assert.Equal(original.PrivateNote, copy.PrivateNote);
        Assert.Equal(original.LearningDifficulty, copy.LearningDifficulty);
        Assert.Equal(original.SkillArea, copy.SkillArea);
        Assert.Equal(original.Level, copy.Level);
        Assert.Equal(original.Questions.Count, copy.Questions.Count);
    }

    [Fact]
    public void DuplicateAsDraft_DeepCopiesQuestions()
    {
        var original = Draft();

        var copy = original.DuplicateAsDraft();
        copy.Questions[0].Options[0].Text = "CHANGED";

        Assert.Equal("A", original.Questions[0].Options[0].Text);
    }

    [Fact]
    public void DuplicateAsDraft_DoesNotCopyTheAudioFile()
    {
        var original = Draft();
        original.SetAudioFile("f-1");

        var copy = original.DuplicateAsDraft();

        Assert.Null(copy.AudioFileId);
        Assert.Equal("f-1", original.AudioFileId);
    }

    [Fact]
    public void DuplicateAsDraft_KeepsTheTitleWithinTheMaximumLength()
    {
        var original = Draft(new string('a', Exercise.MaxTitleLength));

        var copy = original.DuplicateAsDraft();

        Assert.True(copy.Title.Length <= Exercise.MaxTitleLength);
        Assert.EndsWith("(نسخة)", copy.Title);
    }
}
