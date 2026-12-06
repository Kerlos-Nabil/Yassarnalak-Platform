using Yassarnalak.Domain.Enums;

namespace Yassarnalak.Domain.Entities;

public class Booking
{
    public string Id { get; set; } = Guid.NewGuid().ToString();

    public string ParentId { get; set; } = null!;

    public string ChildId { get; set; } = null!;

    public string DoctorId { get; set; } = null!;

    public DateOnly Date { get; set; }

    public string Slot { get; set; } = null!;

    public BookingStatus Status { get; set; } = BookingStatus.Confirmed;

    public string? Notes { get; set; }

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public DateTimeOffset? UpdatedAt { get; set; }

    public DateTimeOffset? CancelledAt { get; set; }

    public Parent Parent { get; set; } = null!;

    public Child Child { get; set; } = null!;

    public Doctor Doctor { get; set; } = null!;
}
