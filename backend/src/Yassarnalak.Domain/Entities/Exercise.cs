using Yassarnalak.Domain.Enums;
using Yassarnalak.Domain.Exceptions;

namespace Yassarnalak.Domain.Entities;

public class Exercise
{
    public const int MaxQuestions = 5;
    public const int MaxOptionsPerQuestion = 4;
    public const int MaxTitleLength = 150;
    private const int DefaultMinOptionsPerQuestion = 2;
    private const string CopySuffix = " (نسخة)";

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

    /// <summary>Reference returned by the file storage service. Null when the exercise has no audio.</summary>
    public string? AudioFileId { get; private set; }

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

    /// <summary>Throws a 409 if the exercise is archived. Archived exercises are read-only.</summary>
    public void EnsureEditable()
    {
        if (Status == ExerciseStatus.Archived)
        {
            throw new ConflictException("Archived exercises cannot be edited.");
        }
    }

    /// <summary>
    /// Replaces the content of a draft or a published exercise (endpoint #41).
    /// A published exercise is visible to children, so the new content must still be publishable.
    /// </summary>
    public void UpdateContent(
        string title,
        LearningDifficulty? learningDifficulty,
        string? skillArea,
        SkillLevel? level,
        IEnumerable<ExerciseQuestion>? questions,
        string? audioText,
        string? privateNote,
        ExerciseTemplate template)
    {
        EnsureEditable();

        var questionList = questions?.ToList() ?? new List<ExerciseQuestion>();

        // Validate the NEW values before touching any property, so a rejected
        // edit never leaves the entity half-changed.
        if (Status == ExerciseStatus.Published)
        {
            var errors = CollectPublishErrors(
                learningDifficulty,
                skillArea,
                level,
                questionList,
                audioText,
                template);

            if (errors.Count > 0)
            {
                throw new ValidationException("A published exercise must stay complete.", errors);
            }
        }

        SetContent(
            title,
            learningDifficulty,
            skillArea,
            level,
            questionList,
            audioText,
            privateNote);
    }

    /// <summary>
    /// Runs the strict publish checks (endpoint #43, step 1). Throws a ValidationException
    /// with field-level errors. Does not change the exercise.
    /// </summary>
    public void EnsureCanPublish(ExerciseTemplate template)
    {
        if (Status == ExerciseStatus.Archived)
        {
            throw new ConflictException("Archived exercises cannot be published.");
        }

        var errors = CollectPublishErrors(
            LearningDifficulty,
            SkillArea,
            Level,
            Questions,
            AudioText,
            template);

        if (errors.Count > 0)
        {
            throw new ValidationException("The exercise is not ready to be published.", errors);
        }
    }

    /// <summary>Sets the status to Published. Call it only after the audio step succeeded.</summary>
    public void MarkPublished()
    {
        if (Status == ExerciseStatus.Published)
        {
            return;
        }

        Status = ExerciseStatus.Published;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    /// <summary>
    /// Removes the exercise from the library and from new assignments (endpoint #46).
    /// Past results are untouched. Archiving twice is a no-op.
    /// </summary>
    public void Archive()
    {
        if (Status == ExerciseStatus.Archived)
        {
            return;
        }

        Status = ExerciseStatus.Archived;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    /// <summary>Attaches (or, with null, removes) the stored audio file reference.</summary>
    public void SetAudioFile(string? audioFileId)
    {
        EnsureEditable();

        AudioFileId = string.IsNullOrWhiteSpace(audioFileId) ? null : audioFileId;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    /// <summary>
    /// Builds a new DRAFT copy for the same specialist (endpoint #45).
    /// The audio file is NOT copied: two exercises must never share one stored file.
    /// Works on archived exercises too, as a way to bring one back.
    /// </summary>
    public Exercise DuplicateAsDraft()
    {
        var maxBaseLength = MaxTitleLength - CopySuffix.Length;
        var baseTitle = Title.Length > maxBaseLength
            ? Title[..maxBaseLength].TrimEnd()
            : Title;

        // Deep copy: the copy must not share question/option objects with the original.
        var copiedQuestions = Questions
            .Select(q => new ExerciseQuestion
            {
                Question = q.Question,
                CorrectOptionId = q.CorrectOptionId,
                Options = q.Options
                    .Select(o => new ExerciseOption { Id = o.Id, Text = o.Text })
                    .ToList()
            })
            .ToList();

        return CreateDraft(
            SpecialistId,
            TemplateId,
            baseTitle + CopySuffix,
            LearningDifficulty,
            SkillArea,
            Level,
            copiedQuestions,
            AudioText,
            PrivateNote);
    }

    // Shared by CreateDraft and UpdateContent.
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

        var trimmedTitle = title.Trim();
        if (trimmedTitle.Length > MaxTitleLength)
        {
            throw new DomainValidationException(
                $"Title cannot exceed {MaxTitleLength} characters.");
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

        Title = trimmedTitle;
        LearningDifficulty = learningDifficulty;
        SkillArea = skillArea;
        Level = level;
        Questions = questionList;
        AudioText = audioText;
        PrivateNote = privateNote;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    // The strict rules. It is static and takes values (not "this"), so it can check
    // either the current state (publish, #43) or proposed new content (#41).
    // Keys of the returned dictionary are the field names the form can highlight,
    // e.g. "level" or "questions[2].options".
    private static Dictionary<string, string[]> CollectPublishErrors(
        LearningDifficulty? learningDifficulty,
        string? skillArea,
        SkillLevel? level,
        IReadOnlyList<ExerciseQuestion> questions,
        string? audioText,
        ExerciseTemplate template)
    {
        var errors = new Dictionary<string, List<string>>();

        void Add(string field, string message)
        {
            if (!errors.TryGetValue(field, out var list))
            {
                list = new List<string>();
                errors[field] = list;
            }

            list.Add(message);
        }

        // "Required fields" come from the template, so one backend serves every template.
        bool IsRequired(string key) => template.Fields.Any(f => f.key == key && f.Required);

        var optionsField = template.Fields.FirstOrDefault(f => f.key == "options");
        var minOptions = optionsField?.Min ?? DefaultMinOptionsPerQuestion;
        var maxOptions = Math.Min(optionsField?.Max ?? MaxOptionsPerQuestion, MaxOptionsPerQuestion);

        if (learningDifficulty is null || learningDifficulty == Enums.LearningDifficulty.Unknown)
        {
            Add("learningDifficulty", "Learning difficulty is required to publish.");
        }

        if (string.IsNullOrWhiteSpace(skillArea))
        {
            Add("skillArea", "Skill area is required to publish.");
        }

        if (level is null)
        {
            Add("level", "Level is required to publish.");
        }

        if (IsRequired("audioText") && string.IsNullOrWhiteSpace(audioText))
        {
            Add("audioText", "The spoken text is required to publish.");
        }

        if (questions.Count < 1 || questions.Count > MaxQuestions)
        {
            Add("questions", $"Between 1 and {MaxQuestions} questions are required to publish (found {questions.Count}).");
        }

        for (var i = 0; i < questions.Count; i++)
        {
            var question = questions[i];
            var path = $"questions[{i}]";

            if (IsRequired("question") && string.IsNullOrWhiteSpace(question.Question))
            {
                Add($"{path}.question", "The question text is required.");
            }

            if (question.Options.Count < minOptions || question.Options.Count > maxOptions)
            {
                Add($"{path}.options", $"A question needs between {minOptions} and {maxOptions} options.");
            }

            if (question.Options.Any(o => string.IsNullOrWhiteSpace(o.Text)))
            {
                Add($"{path}.options", "Options cannot be empty.");
            }

            if (question.Options.Select(o => o.Id).Distinct().Count() != question.Options.Count)
            {
                Add($"{path}.options", "Option ids must be unique.");
            }

            var correctCount = string.IsNullOrWhiteSpace(question.CorrectOptionId)
                ? 0
                : question.Options.Count(o => o.Id == question.CorrectOptionId);

            if (correctCount != 1)
            {
                Add($"{path}.correctOptionId", "Exactly one option must be marked as correct.");
            }
        }

        return errors.ToDictionary(kv => kv.Key, kv => kv.Value.ToArray());
    }
}
