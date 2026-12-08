using Yassarnalak.Application.Common.Models;
using Yassarnalak.Application.Features.Notifications.DTOs;
using Yassarnalak.Application.Interfaces;
using Yassarnalak.Domain.Exceptions;

namespace Yassarnalak.Application.Features.Notifications;

public class NotificationService : INotificationService
{
    private const int DefaultPageSize = 12;
    private const int MaxPageSize = 50;

    private readonly INotificationRepository _notifications;
    private readonly IUnitOfWork _unitOfWork;

    public NotificationService(INotificationRepository notifications, IUnitOfWork unitOfWork)
    {
        _notifications = notifications;
        _unitOfWork = unitOfWork;
    }

    // #73
    public async Task<PagedResult<NotificationDto>> ListAsync(
        string userId,
        NotificationListQuery query,
        CancellationToken ct = default)
    {
        var page = Math.Max(query.Page, 1);
        var pageSize = query.PageSize <= 0
            ? DefaultPageSize
            : Math.Min(query.PageSize, MaxPageSize);

        var (items, totalCount) = await _notifications.ListForUserAsync(
            userId, query.UnreadOnly, page, pageSize, ct);

        return PagedResult<NotificationDto>.Create(items, page, pageSize, totalCount);
    }

    // #74
    public async Task<UnreadCountDto> GetUnreadCountAsync(string userId, CancellationToken ct = default)
    {
        var count = await _notifications.GetUnreadCountAsync(userId, ct);
        return new UnreadCountDto { Count = count };
    }

    // #75
    public async Task<NotificationDto> MarkAsReadAsync(
        string userId,
        Guid id,
        CancellationToken ct = default)
    {
        var notification = await _notifications.GetOwnedTrackedAsync(userId, id, ct)
            ?? throw new NotFoundException("Notification not found.");

        if (!notification.IsRead)
        {
            notification.MarkAsRead();
            await _unitOfWork.SaveChangesAsync(ct);
        }

        return new NotificationDto
        {
            Id = notification.Id,
            Type = notification.Type,
            Title = notification.Title,
            Message = notification.Message,
            TargetType = notification.TargetType,
            TargetId = notification.TargetId,
            IsRead = notification.IsRead,
            CreatedAt = notification.CreatedAt
        };
    }

    // #76
    public async Task<MarkAllReadResultDto> MarkAllAsReadAsync(
        string userId,
        CancellationToken ct = default)
    {
        var unread = await _notifications.GetUnreadOwnedTrackedAsync(userId, ct);

        foreach (var notification in unread)
        {
            notification.MarkAsRead();
        }

        if (unread.Count > 0)
        {
            await _unitOfWork.SaveChangesAsync(ct);
        }

        return new MarkAllReadResultDto { Updated = unread.Count };
    }
}
