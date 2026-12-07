using Yassarnalak.Domain.Enums;

namespace Yassarnalak.Application.Features.Notifications.DTOs;

public class NotificationDto
{
    public Guid Id { get; set; }

    public NotificationType Type { get; set; }

    public string Title { get; set; } = null!;

    public string Message { get; set; } = null!;

    public string? TargetType { get; set; }

    public string? TargetId { get; set; }

    public bool IsRead { get; set; }

    public DateTimeOffset CreatedAt { get; set; }
}

public class NotificationListQuery
{
    public bool UnreadOnly { get; set; }

    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 12;
}

public class UnreadCountDto
{
    public int Count { get; set; }
}

public class MarkAllReadResultDto
{
    /// <summary>How many notifications were changed from unread to read.</summary>
    public int Updated { get; set; }
}
