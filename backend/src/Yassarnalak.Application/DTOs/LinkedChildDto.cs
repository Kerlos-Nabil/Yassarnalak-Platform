namespace Yassarnalak.Application.DTOs;

public class LinkedChildDto
{
    public string ChildId { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string AgeText { get; set; } = null!;

    public string? LearningDifficulty { get; set; }

    public DateTimeOffset LinkedSince { get; set; }

    public DateTimeOffset? LastActivityAt { get; set; }
}