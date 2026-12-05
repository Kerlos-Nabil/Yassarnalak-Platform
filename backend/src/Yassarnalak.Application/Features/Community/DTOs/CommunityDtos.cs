using System.ComponentModel.DataAnnotations;
using Yassarnalak.Domain.Enums;

namespace Yassarnalak.Application.Features.Community.DTOs;

public class SubmitQuestionRequestDto
{
    [Required(ErrorMessage = "Category is required.")]
    [MaxLength(50)]
    public string Category { get; set; } = null!;

    [Required(ErrorMessage = "Title is required.")]
    [StringLength(200, MinimumLength = 5, ErrorMessage = "Title must be between 5 and 200 characters.")]
    public string Title { get; set; } = null!;

    [Required(ErrorMessage = "Body is required.")]
    [StringLength(2000, MinimumLength = 10, ErrorMessage = "Body must be between 10 and 2000 characters.")]
    public string Body { get; set; } = null!;
}

public class SubmitAnswerRequestDto
{
    [Required(ErrorMessage = "Answer body is required.")]
    [StringLength(3000, MinimumLength = 5, ErrorMessage = "Answer must be between 5 and 3000 characters.")]
    public string Body { get; set; } = null!;
}

public class QuestionAnswerDto
{
    public string Id { get; init; } = null!;

    public string Body { get; init; } = null!;

    public string SpecialistName { get; init; } = null!;

    public DateTimeOffset CreatedAt { get; init; }
}

public class MyQuestionDto
{
    public string Id { get; init; } = null!;

    public string Category { get; init; } = null!;

    public string Title { get; init; } = null!;

    public string Body { get; init; } = null!;

    public QuestionStatus Status { get; init; }

    public bool IsPublished { get; init; }

    public DateTimeOffset CreatedAt { get; init; }

    public DateTimeOffset? PublishedAt { get; init; }

    public QuestionAnswerDto? Answer { get; init; }
}

public class SpecialistQuestionDto
{
    public string Id { get; init; } = null!;

    public string Category { get; init; } = null!;

    public string Title { get; init; } = null!;

    public string Body { get; init; } = null!;

    public QuestionStatus Status { get; init; }

    public bool IsPublished { get; init; }

    public DateTimeOffset CreatedAt { get; init; }

    public DateTimeOffset? PublishedAt { get; init; }

    public QuestionAnswerDto? Answer { get; init; }
}

public class QuestionDetailsDto
{
    public string Id { get; init; } = null!;

    public string Category { get; init; } = null!;

    public string Title { get; init; } = null!;

    public string Body { get; init; } = null!;

    public QuestionStatus Status { get; init; }

    public bool IsPublished { get; init; }

    public DateTimeOffset CreatedAt { get; init; }

    public DateTimeOffset? PublishedAt { get; init; }

    public QuestionAnswerDto? Answer { get; init; }
}

public class PublicAnswerDto
{
    public string Id { get; init; } = null!;

    public string Body { get; init; } = null!;

    public string SpecialistName { get; init; } = null!;
}

public class CommunityQuestionFeedItemDto
{
    public string Id { get; init; } = null!;

    public string Category { get; init; } = null!;

    public string Title { get; init; } = null!;

    public string Body { get; init; } = null!;

    public PublicAnswerDto Answer { get; init; } = null!;

    public int LikeCount { get; init; }

    public bool LikedByMe { get; init; }

    public DateTimeOffset PublishedAt { get; init; }
}

public class CommunitySummaryDto
{
    public string Key { get; init; } = null!;

    public string Label { get; init; } = null!;

    public string Blurb { get; init; } = null!;

    public int PublishedCount { get; init; }
}

public class ToggleLikeResponseDto
{
    public bool Liked { get; init; }

    public int LikeCount { get; init; }
}
