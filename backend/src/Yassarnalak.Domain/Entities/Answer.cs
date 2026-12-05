namespace Yassarnalak.Domain.Entities;

public class Answer
{
    public string Id { get; set; } = Guid.NewGuid().ToString();

    public string QuestionId { get; set; } = null!;

    public string SpecialistId { get; set; } = null!;

    public string Body { get; set; } = null!;

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public Question Question { get; set; } = null!;

    public Specialist Specialist { get; set; } = null!;
}
