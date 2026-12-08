using System.Text.Json;
using Yassarnalak.Application.Features.Bookings.DTOs;

namespace Yassarnalak.Application.Features.Bookings;

internal static class DoctorScheduleHelper
{
    private static readonly List<int> DefaultWorkDays = [0, 1, 2, 3, 4];
    private static readonly List<string> DefaultSlots = ["4:00 م", "5:00 م", "6:00 م", "7:00 م"];

    private static readonly TimeZoneInfo EgyptTimeZone = ResolveEgyptTimeZone();

    public static DateOnly EgyptToday()
    {
        var egyptNow = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, EgyptTimeZone);
        return DateOnly.FromDateTime(egyptNow);
    }

    private static TimeZoneInfo ResolveEgyptTimeZone()
    {
        foreach (var id in new[] { "Egypt Standard Time", "Africa/Cairo" })
        {
            try
            {
                return TimeZoneInfo.FindSystemTimeZoneById(id);
            }
            catch (TimeZoneNotFoundException)
            {
            }
        }

        return TimeZoneInfo.CreateCustomTimeZone("EgyptFallback", TimeSpan.FromHours(2), "Egypt", "Egypt");
    }

    public static List<int> ParseWorkDays(string? json)
    {
        if (json is null)
        {
            return new List<int>(DefaultWorkDays);
        }

        try
        {
            var parsed = JsonSerializer.Deserialize<List<int>>(json);
            return parsed ?? new List<int>();
        }
        catch
        {
            return new List<int>(DefaultWorkDays);
        }
    }

    public static List<string> ParseSlots(string? json)
    {
        if (json is null)
        {
            return new List<string>(DefaultSlots);
        }

        try
        {
            var parsed = JsonSerializer.Deserialize<List<string>>(json);
            return parsed ?? new List<string>();
        }
        catch
        {
            return new List<string>(DefaultSlots);
        }
    }

    public static List<DoctorAvailabilityDayDto> BuildAvailability(
        List<int> workDays,
        List<string> slots,
        IReadOnlySet<(DateOnly Date, string Slot)> takenSlots,
        int daysCount = 6)
    {
        if (workDays.Count == 0 || slots.Count == 0 || daysCount <= 0)
        {
            return new List<DoctorAvailabilityDayDto>();
        }

        var today = EgyptToday();
        var result = new List<DoctorAvailabilityDayDto>();

        for (var offset = 1; offset <= 30 && result.Count < daysCount; offset++)
        {
            var date = today.AddDays(offset);
            if (!workDays.Contains((int)date.DayOfWeek))
            {
                continue;
            }

            result.Add(new DoctorAvailabilityDayDto
            {
                Date = date.ToString("yyyy-MM-dd"),
                Slots = slots.Select(s => new DoctorAvailabilitySlotDto
                {
                    Time = s,
                    Taken = takenSlots.Contains((date, s))
                }).ToList()
            });
        }

        return result;
    }

    public static string? FindNextFreeSlot(
        List<int> workDays,
        List<string> slots,
        IReadOnlySet<(DateOnly Date, string Slot)> takenSlots)
    {
        var days = BuildAvailability(workDays, slots, takenSlots, 6);
        foreach (var day in days)
        {
            var free = day.Slots.FirstOrDefault(s => !s.Taken);
            if (free is not null)
            {
                return $"{day.Date} — {free.Time}";
            }
        }

        return null;
    }
}
