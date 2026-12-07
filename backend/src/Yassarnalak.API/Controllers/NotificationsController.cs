using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Yassarnalak.Application.Common.Models;
using Yassarnalak.Application.Features.Notifications;
using Yassarnalak.Application.Features.Notifications.DTOs;

namespace Yassarnalak.API.Controllers;

[ApiController]
[Route("api/notifications")]
[Authorize] // any logged-in user; ownership is enforced inside the service
public class NotificationsController : ControllerBase
{
    private readonly INotificationService _notificationService;

    public NotificationsController(INotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    // The id of the logged-in user, from the JWT. The middleware turns this exception into a 401.
    private string CurrentUserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? throw new UnauthorizedAccessException("Invalid user identifier in token.");

    // #73
    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] NotificationListQuery query,
        CancellationToken ct)
    {
        var result = await _notificationService.ListAsync(CurrentUserId, query, ct);

        return Ok(ApiResponse<PagedResult<NotificationDto>>.Ok(result));
    }

    // #74
    [HttpGet("unread-count")]
    public async Task<IActionResult> UnreadCount(CancellationToken ct)
    {
        var result = await _notificationService.GetUnreadCountAsync(CurrentUserId, ct);

        return Ok(ApiResponse<UnreadCountDto>.Ok(result));
    }

    // #75
    [HttpPost("{id:guid}/read")]
    public async Task<IActionResult> MarkAsRead(Guid id, CancellationToken ct)
    {
        var result = await _notificationService.MarkAsReadAsync(CurrentUserId, id, ct);

        return Ok(ApiResponse<NotificationDto>.Ok(result));
    }

    // #76
    [HttpPost("read-all")]
    public async Task<IActionResult> MarkAllAsRead(CancellationToken ct)
    {
        var result = await _notificationService.MarkAllAsReadAsync(CurrentUserId, ct);

        return Ok(ApiResponse<MarkAllReadResultDto>.Ok(result));
    }
}
