

namespace Yassarnalak.Application.DTOs;

public class AvailabilityDayDto
{
    public DateOnly Date { get; set; }

    public List<AvailabilitySlotDto> Slots { get; set; } = new();
}

public class AvailabilitySlotDto
{
    public string Time { get; set; } = null!;

    public bool Taken { get; set; }
}
