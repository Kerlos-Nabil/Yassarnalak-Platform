using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Yassarnalak.Application.Features.Notifications.DTOs;
using Yassarnalak.Application.Interfaces;
using Yassarnalak.Domain.Entities;
using Yassarnalak.Infrastructure.Persistence.Context;

namespace Yassarnalak.Infrastructure.Repositories;

public class NotificationRepository : INotificationRepository
{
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

    private readonly ApplicationDbContext _context;

    public NotificationRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<(List<NotificationDto> Items, int TotalCount)> ListForUserAsync(
        string userId,
        bool unreadOnly,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var notifications = _context.Notifications
            .AsNoTracking()
            .Where(n => n.UserId == userId);

        if (unreadOnly)
        {
            notifications = notifications.Where(n => !n.IsRead);
        }

        var totalCount = await notifications.CountAsync(cancellationToken);

        var items = await notifications
            .OrderByDescending(n => n.CreatedAt)
            .ThenByDescending(n => n.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(Projection)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public Task<int> GetUnreadCountAsync(string userId, CancellationToken cancellationToken = default) =>
        _context.Notifications
            .AsNoTracking()
            .CountAsync(n => n.UserId == userId && !n.IsRead, cancellationToken);

    public Task<Notification?> GetOwnedTrackedAsync(string userId, Guid id, CancellationToken cancellationToken = default) =>
        _context.Notifications
            .FirstOrDefaultAsync(n => n.UserId == userId && n.Id == id, cancellationToken);

    public Task<List<Notification>> GetUnreadOwnedTrackedAsync(string userId, CancellationToken cancellationToken = default) =>
        _context.Notifications
            .Where(n => n.UserId == userId && !n.IsRead)
            .ToListAsync(cancellationToken);
}
