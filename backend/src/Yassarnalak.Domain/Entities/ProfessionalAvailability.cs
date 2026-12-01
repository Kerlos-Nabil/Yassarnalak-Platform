namespace Yassarnalak.Domain.Entities;

public class ProfessionalAvailability
{
    public int Id { get; set; }

    public string ProfessionalId { get; set; } = null!;

    // 0 = Sunday, 1 = Monday, ... 6 = Saturday
    public int DayOfWeek { get; set; }

    public TimeOnly StartTime { get; set; }

    public TimeOnly EndTime { get; set; }

    public int SlotDurationMinutes { get; set; } = 60;

    public Professional Professional { get; set; } = null!;
}