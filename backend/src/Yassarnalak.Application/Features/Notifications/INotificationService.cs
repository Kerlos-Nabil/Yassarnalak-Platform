using Yassarnalak.Application.Common.Models;
using Yassarnalak.Application.Features.Notifications.DTOs;

namespace Yassarnalak.Application.Features.Notifications;

public interface INotificationService
{
    // #73
    Task<PagedResult<NotificationDto>> ListAsync(
        string userId,
        NotificationListQuery query,
        CancellationToken ct = default);

    // #74
    Task<UnreadCountDto> GetUnreadCountAsync(string userId, CancellationToken ct = default);
}
