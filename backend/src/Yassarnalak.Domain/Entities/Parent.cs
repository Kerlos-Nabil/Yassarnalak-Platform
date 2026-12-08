namespace Yassarnalak.Domain.Entities;

public class Parent : ApplicationUser
{
    public string? Address { get; set; }

    public string? RelationType { get; set; }

    public ICollection<Child> Children { get; set; } = new List<Child>();

    public ICollection<Question> Questions { get; set; } = new List<Question>();

    public ICollection<QuestionLike> QuestionLikes { get; set; } = new List<QuestionLike>();

    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
