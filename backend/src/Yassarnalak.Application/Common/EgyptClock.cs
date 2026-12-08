namespace Yassarnalak.Application.Common;

internal static class EgyptClock
{
    private static readonly TimeZoneInfo EgyptTimeZone = ResolveEgyptTimeZone();

    /// <summary>
    /// Returns the current calendar date in Egypt local time (handles Cairo DST cleanly).
    /// </summary>
    public static DateOnly Today()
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
}
