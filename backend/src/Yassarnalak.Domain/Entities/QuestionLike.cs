namespace Yassarnalak.Domain.Entities;

public class QuestionLike
{
    public string Id { get; set; } = Guid.NewGuid().ToString();

    public string QuestionId { get; set; } = null!;

    public string ParentId { get; set; } = null!;

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public Question Question { get; set; } = null!;

    public Parent Parent { get; set; } = null!;
}
