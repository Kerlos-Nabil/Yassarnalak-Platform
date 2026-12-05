namespace Yassarnalak.Application.DTOs;

public class TimeseriesPointDto
{
    public string Date { get; set; } = string.Empty;
    public double Value { get; set; }
}

public class AdminAnalyticsTimeseriesDto
{
    public string Metric { get; set; } = string.Empty;
    public DateTimeOffset From { get; set; }
    public DateTimeOffset To { get; set; }
    public List<TimeseriesPointDto> Points { get; set; } = new();
}