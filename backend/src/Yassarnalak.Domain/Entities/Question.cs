using Yassarnalak.Domain.Enums;
using Yassarnalak.Domain.Exceptions;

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

    public void MarkAnswered(DateTimeOffset now)
    {
        if (Status != QuestionStatus.Pending || Answer is not null)
        {
            throw new ConflictException("This question has already been answered.");
        }

        Status = QuestionStatus.Answered;
        UpdatedAt = now;
    }

    public void Publish(DateTimeOffset now)
    {
        if (Status == QuestionStatus.Pending || Answer is null)
        {
            throw new ValidationException("Question must be answered before it can be published.");
        }

        if (Status == QuestionStatus.Published)
        {
            throw new ConflictException("This question is already published.");
        }

        Status = QuestionStatus.Published;
        PublishedAt = now;
        UpdatedAt = now;
    }
}
