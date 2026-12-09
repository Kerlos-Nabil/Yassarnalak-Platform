using Yassarnalak.Application.Features.Notifications.DTOs;
using Yassarnalak.Domain.Entities;

namespace Yassarnalak.Application.Interfaces;

public interface INotificationRepository
{
    Task<(List<NotificationDto> Items, int TotalCount)> ListForUserAsync(
        string userId,
        bool unreadOnly,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<int> GetUnreadCountAsync(string userId, CancellationToken cancellationToken = default);

    Task<Notification?> GetOwnedTrackedAsync(string userId, Guid id, CancellationToken cancellationToken = default);

    Task<List<Notification>> GetUnreadOwnedTrackedAsync(string userId, CancellationToken cancellationToken = default);
}
