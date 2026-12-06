using Yassarnalak.Domain.Enums;

namespace Yassarnalak.Application.Features.Exercises.DTOs;

/// <summary>
/// What the child will see and hear, plus correctOptionId for the specialist.
/// Intentionally has no privateNote and no audioText: for a listening exercise the
/// spoken text is the answer, so showing it would not be "what the child sees".
/// </summary>
public class ExercisePreviewDto
{
    public Guid Id { get; set; }

    public string TemplateId { get; set; } = null!;

    /// <summary>Tells the child's screen how to draw the exercise (from the template).</summary>
    public string LayoutKey { get; set; } = null!;

    public string Title { get; set; } = null!;

    public string? SkillArea { get; set; }

    public SkillLevel? Level { get; set; }

    public ExerciseStatus Status { get; set; }

    public List<ExerciseQuestionDto> Questions { get; set; } = new();

    /// <summary>Null until audio exists (file storage and text-to-speech are not merged yet).</summary>
    public string? AudioUrl { get; set; }
}
