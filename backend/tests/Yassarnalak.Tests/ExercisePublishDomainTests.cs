using Yassarnalak.Domain.Entities;
using Yassarnalak.Domain.Enums;
using Yassarnalak.Domain.Exceptions;

namespace Yassarnalak.Tests;

public class ExercisePublishDomainTests
{
    private static ExerciseTemplate Template() => new()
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
    };

    private static List<ExerciseQuestion> ValidQuestions(int count = 5) =>
        Enumerable.Range(1, count)
            .Select(i => new ExerciseQuestion
            {
                Question = $"Question {i}",
                CorrectOptionId = "o1",
                Options = new List<ExerciseOption>
                {
                    new() { Id = "o1", Text = "A" },
                    new() { Id = "o2", Text = "B" }
                }
            })
            .ToList();

    private static Exercise Draft(
        LearningDifficulty? learningDifficulty = LearningDifficulty.Dyslexia,
        string? skillArea = "reading",
        SkillLevel? level = SkillLevel.Easy,
        List<ExerciseQuestion>? questions = null,
        string? audioText = "word") =>
        Exercise.CreateDraft(
            "spec-1",
            "listen-choose",
            "Title",
            learningDifficulty,
            skillArea,
            level,
            questions ?? ValidQuestions(),
            audioText,
            null);

    private static ValidationException PublishErrors(Exercise exercise) =>
        Assert.Throws<ValidationException>(() => exercise.EnsureCanPublish(Template()));

    [Fact]
    public void EnsureCanPublish_PassesForCompleteExercise()
    {
        var exercise = Draft();

        exercise.EnsureCanPublish(Template()); // must not throw
    }

    [Fact]
    public void EnsureCanPublish_ReportsMissingMetadataAsFieldErrors()
    {
        var exercise = Draft(learningDifficulty: null, skillArea: null, level: null, audioText: null);

        var ex = PublishErrors(exercise);

        Assert.NotNull(ex.Errors);
        Assert.Contains("learningDifficulty", ex.Errors!.Keys);
        Assert.Contains("skillArea", ex.Errors.Keys);
        Assert.Contains("level", ex.Errors.Keys);
        Assert.Contains("audioText", ex.Errors.Keys);
    }

    [Fact]
    public void EnsureCanPublish_TreatsUnknownLearningDifficultyAsMissing()
    {
        var ex = PublishErrors(Draft(learningDifficulty: LearningDifficulty.Unknown));

        Assert.Contains("learningDifficulty", ex.Errors!.Keys);
    }

    [Fact]
    public void EnsureCanPublish_RequiresExactlyFiveQuestions()
    {
        var ex = PublishErrors(Draft(questions: ValidQuestions(4)));

        Assert.Contains("questions", ex.Errors!.Keys);
    }

    [Fact]
    public void EnsureCanPublish_RejectsEmptyOptionSingleOptionAndMissingCorrectAnswer()
    {
        var questions = ValidQuestions();
        questions[0].Options[1].Text = "  ";                    // empty option
        questions[1].Options.RemoveAt(1);                        // only one option
        questions[2].CorrectOptionId = null;                     // no correct answer
        questions[3].CorrectOptionId = "does-not-exist";         // correct id matches nothing
        questions[4].Options[1].Id = "o1";                       // duplicate option ids

        var ex = PublishErrors(Draft(questions: questions));

        Assert.Contains("questions[0].options", ex.Errors!.Keys);
        Assert.Contains("questions[1].options", ex.Errors.Keys);
        Assert.Contains("questions[2].correctOptionId", ex.Errors.Keys);
        Assert.Contains("questions[3].correctOptionId", ex.Errors.Keys);
        Assert.Contains("questions[4].options", ex.Errors.Keys);
    }

    [Fact]
    public void EnsureCanPublish_DoesNotChangeTheExercise()
    {
        var exercise = Draft(level: null);

        PublishErrors(exercise);

        Assert.Equal(ExerciseStatus.Draft, exercise.Status);
        Assert.Null(exercise.Level);
    }

    [Fact]
    public void MarkPublished_SetsStatusAndIsIdempotent()
    {
        var exercise = Draft();

        exercise.MarkPublished();
        var firstUpdate = exercise.UpdatedAt;
        exercise.MarkPublished();

        Assert.Equal(ExerciseStatus.Published, exercise.Status);
        Assert.Equal(firstUpdate, exercise.UpdatedAt);
    }
}
