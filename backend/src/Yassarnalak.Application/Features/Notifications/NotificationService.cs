using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Yassarnalak.Application.Common.Models;
using Yassarnalak.Application.Features.Notifications.DTOs;
using Yassarnalak.Application.Interfaces;
using Yassarnalak.Domain.Entities;

namespace Yassarnalak.Application.Features.Notifications;

public class NotificationService : INotificationService
{
    private const int DefaultPageSize = 12;
    private const int MaxPageSize = 50;

    // One mapping used for the paged list query (translated to SQL).
    private static readonly Expression<Func<Notification, NotificationDto>> Projection = n => new NotificationDto
    {
        Id = n.Id,
        Type = n.Type,
        Title = n.Title,
        Message = n.Message,
        TargetType = n.TargetType,
        TargetId = n.TargetId,
        IsRead = n.IsRead,
        CreatedAt = n.CreatedAt
    };

    private readonly IApplicationDbContext _db;

    public NotificationService(IApplicationDbContext db)
    {
        _db = db;
    }

    // #73
    public async Task<PagedResult<NotificationDto>> ListAsync(
        string userId,
        NotificationListQuery query,
        CancellationToken ct = default)
    {
        // 1. Clamp paging before building the query (same rule as ExerciseService.ListMineAsync).
        var page = Math.Max(query.Page, 1);
        var pageSize = query.PageSize <= 0
            ? DefaultPageSize
            : Math.Min(query.PageSize, MaxPageSize);

        // 2. Ownership is the security boundary: only MY rows, always.
        var notifications = OwnedBy(userId).AsNoTracking();

        // 3. Optional filter.
        if (query.UnreadOnly)
        {
            notifications = notifications.Where(n => !n.IsRead);
        }

        // 4. Count the whole filtered set before paging.
        var totalCount = await notifications.CountAsync(ct);

        // 5. Newest first. Id is the stable tie-breaker.
        var items = await notifications
            .OrderByDescending(n => n.CreatedAt)
            .ThenByDescending(n => n.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(Projection)
            .ToListAsync(ct);

        return PagedResult<NotificationDto>.Create(items, page, pageSize, totalCount);
    }

    // #74
    public async Task<UnreadCountDto> GetUnreadCountAsync(string userId, CancellationToken ct = default)
    {
        // The same ownership boundary as the list: only the caller's rows, only unread ones.
        var count = await OwnedBy(userId).CountAsync(n => !n.IsRead, ct);

        return new UnreadCountDto { Count = count };
    }

    // Ownership filter shared by every notification method. Users only ever see their own rows.
    private IQueryable<Notification> OwnedBy(string userId) =>
        _db.Notifications.Where(n => n.UserId == userId);
}
