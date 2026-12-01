
namespace Yassarnalak.Domain.Entities;

public class Appointment
{
    public int Id { get; set; }

    public string ProfessionalId { get; set; } = null!;

    public string ParentId { get; set; } = null!;

    public string ChildId { get; set; } = null!;

    public DateTime AppointmentDate { get; set; }

    public TimeOnly AppointmentTime { get; set; }

    public string Status { get; set; } = "Pending";

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public Professional Professional { get; set; } = null!;

    public Parent Parent { get; set; } = null!;

    public Child Child { get; set; } = null!;
}
