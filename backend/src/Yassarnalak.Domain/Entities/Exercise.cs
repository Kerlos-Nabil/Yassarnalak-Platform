using Yassarnalak.Domain.Enums;
using Yassarnalak.Domain.Exceptions;

namespace Yassarnalak.Domain.Entities;

public class Exercise
{
    public const int MaxQuestions = 5;
    public const int MaxOptionsPerQuestion = 4;

    // EF Core needs a parameterless constructor. It is private so application code
    // must create an exercise through CreateDraft().
    private Exercise()
    {
    }

    public Guid Id { get; private set; }

    public string SpecialistId { get; private set; } = null!;

    public string TemplateId { get; private set; } = null!;

    public string Title { get; private set; } = null!;

    public LearningDifficulty? LearningDifficulty { get; private set; }

    public string? SkillArea { get; private set; }

    public SkillLevel? Level { get; private set; }

    public List<ExerciseQuestion> Questions { get; private set; } = new();

    public string? AudioText { get; private set; }

    public string? PrivateNote { get; private set; }

    public ExerciseStatus Status { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset UpdatedAt { get; private set; }

    // Navigation properties. EF fills these; application code never sets them manually.
    public Specialist Specialist { get; private set; } = null!;

    public ExerciseTemplate Template { get; private set; } = null!;

    /// <summary>
    /// Creates a new draft. Draft rules are lenient on purpose:
    /// only title and template are required. Strict checks belong to Publish().
    /// </summary>
    public static Exercise CreateDraft(
        string specialistId,
        string templateId,
        string title,
        LearningDifficulty? learningDifficulty,
        string? skillArea,
        SkillLevel? level,
        IEnumerable<ExerciseQuestion>? questions,
        string? audioText,
        string? privateNote)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(specialistId);
        ArgumentException.ThrowIfNullOrWhiteSpace(templateId);

        var exercise = new Exercise
        {
            // Version 7 GUIDs are time-ordered, so new rows append at the end of
            // the index instead of landing at random positions.
            Id = Guid.CreateVersion7(),
            SpecialistId = specialistId,
            TemplateId = templateId,
            Status = ExerciseStatus.Draft,
            CreatedAt = DateTimeOffset.UtcNow
        };

        exercise.SetContent(
            title,
            learningDifficulty,
            skillArea,
            level,
            questions,
            audioText,
            privateNote);

        return exercise;
    }

    // Shared by CreateDraft now and by UpdateDraft (endpoint #41) later.
    private void SetContent(
        string title,
        LearningDifficulty? learningDifficulty,
        string? skillArea,
        SkillLevel? level,
        IEnumerable<ExerciseQuestion>? questions,
        string? audioText,
        string? privateNote)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new DomainValidationException("Title is required.");
        }

        var questionList = questions?.ToList() ?? new List<ExerciseQuestion>();

        if (questionList.Count > MaxQuestions)
        {
            throw new DomainValidationException(
                $"An exercise can have at most {MaxQuestions} questions.");
        }

        if (questionList.Any(q => q.Options.Count > MaxOptionsPerQuestion))
        {
            throw new DomainValidationException(
                $"A question can have at most {MaxOptionsPerQuestion} options.");
        }

        Title = title.Trim();
        LearningDifficulty = learningDifficulty;
        SkillArea = skillArea;
        Level = level;
        Questions = questionList;
        AudioText = audioText;
        PrivateNote = privateNote;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}
