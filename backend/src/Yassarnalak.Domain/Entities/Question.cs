using Yassarnalak.Domain.Enums;

namespace Yassarnalak.Domain.Entities;

public class Question
{
    public string Id { get; set; } = Guid.NewGuid().ToString();

    public string ParentId { get; set; } = null!;

    public string Category { get; set; } = null!;

    public string Title { get; set; } = null!;

    public string Body { get; set; } = null!;

    public QuestionStatus Status { get; set; } = QuestionStatus.Pending;

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public DateTimeOffset? UpdatedAt { get; set; }

    public DateTimeOffset? PublishedAt { get; set; }

    public Parent Parent { get; set; } = null!;

    public Answer? Answer { get; set; }

    public ICollection<QuestionLike> Likes { get; set; } = new List<QuestionLike>();
}
