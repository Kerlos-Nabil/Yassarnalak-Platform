using Yassarnalak.Domain.Enums;
using Yassarnalak.Domain.Exceptions;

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

    public void Cancel(DateTimeOffset now)
    {
        if (Status != BookingStatus.Confirmed)
        {
            throw new ConflictException($"Only confirmed bookings can be cancelled (current status: {Status}).");
        }

        Status = BookingStatus.Cancelled;
        CancelledAt = now;
        UpdatedAt = now;
    }

    public void MarkExamined(DateTimeOffset now)
    {
        if (Status != BookingStatus.Confirmed)
        {
            throw new ConflictException($"Only confirmed bookings can be marked as examined (current status: {Status}).");
        }

        Status = BookingStatus.Examined;
        UpdatedAt = now;
    }
}
