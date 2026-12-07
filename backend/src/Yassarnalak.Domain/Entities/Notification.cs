using Yassarnalak.Domain.Enums;
using Yassarnalak.Domain.Exceptions;

namespace Yassarnalak.Domain.Entities;

/// <summary>One message for one user ("new exercise", "your question was answered").</summary>
public class Notification
{
    public const int MaxTitleLength = 150;
    public const int MaxMessageLength = 500;
    public const int MaxTargetTypeLength = 30;
    public const int MaxTargetIdLength = 450;

    // EF Core needs a parameterless constructor; use Create() everywhere else.
    private Notification()
    {
    }

    public Guid Id { get; private set; }

    /// <summary>The recipient. Identity user ids are strings (same as Assignment.ChildId).</summary>
    public string UserId { get; private set; } = null!;

    public NotificationType Type { get; private set; }

    public string Title { get; private set; } = null!;

    public string Message { get; private set; } = null!;

    /// <summary>What the UI opens when clicked, e.g. "assignment" or "question". Null if nothing to open.</summary>
    public string? TargetType { get; private set; }

    public string? TargetId { get; private set; }

    public bool IsRead { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset? ReadAt { get; private set; }

    public static Notification Create(
        string userId,
        NotificationType type,
        string title,
        string message,
        string? targetType = null,
        string? targetId = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);

        var cleanTitle = (title ?? string.Empty).Trim();
        var cleanMessage = (message ?? string.Empty).Trim();

        if (cleanTitle.Length == 0 || cleanTitle.Length > MaxTitleLength)
        {
            throw new DomainValidationException(
                $"Notification title is required and must be at most {MaxTitleLength} characters.");
        }

        if (cleanMessage.Length == 0 || cleanMessage.Length > MaxMessageLength)
        {
            throw new DomainValidationException(
                $"Notification message is required and must be at most {MaxMessageLength} characters.");
        }

        return new Notification
        {
            // Version 7 GUIDs are time-ordered, so inserts append to the index end (same as Exercise/Assignment).
            Id = Guid.CreateVersion7(),
            UserId = userId,
            Type = type,
            Title = cleanTitle,
            Message = cleanMessage,
            TargetType = string.IsNullOrWhiteSpace(targetType) ? null : targetType.Trim(),
            TargetId = string.IsNullOrWhiteSpace(targetId) ? null : targetId.Trim(),
            IsRead = false,
            CreatedAt = DateTimeOffset.UtcNow
        };
    }

    /// <summary>Idempotent: reading twice keeps the first ReadAt.</summary>
    public void MarkAsRead()
    {
        if (IsRead)
        {
            return;
        }

        IsRead = true;
        ReadAt = DateTimeOffset.UtcNow;
    }
}
