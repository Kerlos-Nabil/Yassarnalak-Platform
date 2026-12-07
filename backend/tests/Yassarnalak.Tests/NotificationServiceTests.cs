using Yassarnalak.Application.Features.Notifications;
using Yassarnalak.Application.Features.Notifications.DTOs;
using Yassarnalak.Domain.Entities;
using Yassarnalak.Domain.Enums;
using Yassarnalak.Domain.Exceptions;
using Yassarnalak.Infrastructure.Persistence.Context;

namespace Yassarnalak.Tests;

public class NotificationServiceTests
{
    private static Notification Add(
        ApplicationDbContext db,
        string userId,
        string title = "Title",
        DateTimeOffset? createdAt = null,
        bool read = false)
    {
        var notification = Notification.Create(
            userId,
            NotificationType.System,
            title,
            "Message",
            "assignment",
            "as-1");

        db.Notifications.Add(notification);

        if (createdAt.HasValue)
        {
            db.Entry(notification).Property(n => n.CreatedAt).CurrentValue = createdAt.Value;
        }

        if (read)
        {
            notification.MarkAsRead();
        }

        return notification;
    }

    // ---------- #73 list ----------

    [Fact]
    public async Task ListAsync_ReturnsOnlyMyNotifications_NewestFirst()
    {
        await using var db = TestSupport.CreateDbContext();
        var now = DateTimeOffset.UtcNow;
        Add(db, "user-1", "Old", now.AddMinutes(-10));
        Add(db, "user-1", "New", now);
        Add(db, "user-2", "Someone else");
        await db.SaveChangesAsync();

        var service = new NotificationService(db);

        var result = await service.ListAsync("user-1", new NotificationListQuery());

        Assert.Equal(2, result.TotalCount);
        Assert.Equal(new[] { "New", "Old" }, result.Items.Select(i => i.Title));
    }

    [Fact]
    public async Task ListAsync_UnreadOnly_HidesReadOnes()
    {
        await using var db = TestSupport.CreateDbContext();
        Add(db, "user-1", "Unread");
        Add(db, "user-1", "Read", read: true);
        await db.SaveChangesAsync();

        var service = new NotificationService(db);

        var result = await service.ListAsync("user-1", new NotificationListQuery { UnreadOnly = true });

        var item = Assert.Single(result.Items);
        Assert.Equal("Unread", item.Title);
    }

    [Fact]
    public async Task ListAsync_ClampsPaging_AndPaginates()
    {
        await using var db = TestSupport.CreateDbContext();
        var now = DateTimeOffset.UtcNow;
        for (var i = 1; i <= 15; i++)
        {
            Add(db, "user-1", $"N{i}", now.AddMinutes(i));
        }
        await db.SaveChangesAsync();

        var service = new NotificationService(db);

        var clamped = await service.ListAsync("user-1", new NotificationListQuery { Page = 0, PageSize = 100 });
        Assert.Equal(1, clamped.Page);
        Assert.Equal(50, clamped.PageSize);
        Assert.Equal(15, clamped.Items.Count);

        var page2 = await service.ListAsync("user-1", new NotificationListQuery { Page = 2, PageSize = 12 });
        Assert.Equal(3, page2.Items.Count);
        Assert.Equal(15, page2.TotalCount);
    }

    [Fact]
    public async Task ListAsync_ProjectsEveryDtoField()
    {
        await using var db = TestSupport.CreateDbContext();
        var notification = Add(db, "user-1", "Title");
        await db.SaveChangesAsync();

        var service = new NotificationService(db);

        var result = await service.ListAsync("user-1", new NotificationListQuery());

        var item = Assert.Single(result.Items);
        Assert.Equal(notification.Id, item.Id);
        Assert.Equal(NotificationType.System, item.Type);
        Assert.Equal("Title", item.Title);
        Assert.Equal("Message", item.Message);
        Assert.Equal("assignment", item.TargetType);
        Assert.Equal("as-1", item.TargetId);
        Assert.False(item.IsRead);
        Assert.Equal(notification.CreatedAt, item.CreatedAt);
    }

    [Fact]
    public async Task ListAsync_ReturnsEmptyPage_ForAUserWithoutNotifications()
    {
        await using var db = TestSupport.CreateDbContext();
        Add(db, "user-2", "Someone else");
        await db.SaveChangesAsync();

        var service = new NotificationService(db);

        var result = await service.ListAsync("user-1", new NotificationListQuery());

        Assert.Empty(result.Items);
        Assert.Equal(0, result.TotalCount);
        Assert.Equal(0, result.TotalPages);
    }

    // ---------- #74 unread count ----------

    [Fact]
    public async Task GetUnreadCountAsync_CountsOnlyMyUnread()
    {
        await using var db = TestSupport.CreateDbContext();
        Add(db, "user-1");
        Add(db, "user-1");
        Add(db, "user-1", read: true);
        Add(db, "user-2");
        await db.SaveChangesAsync();

        var service = new NotificationService(db);

        var result = await service.GetUnreadCountAsync("user-1");

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task GetUnreadCountAsync_ReturnsZero_WhenThereAreNone()
    {
        await using var db = TestSupport.CreateDbContext();
        var service = new NotificationService(db);

        var result = await service.GetUnreadCountAsync("user-1");

        Assert.Equal(0, result.Count);
    }

    [Fact]
    public async Task GetUnreadCountAsync_ReturnsZero_WhenAllMineAreRead()
    {
        await using var db = TestSupport.CreateDbContext();
        Add(db, "user-1", read: true);
        Add(db, "user-1", read: true);
        Add(db, "user-2");
        await db.SaveChangesAsync();

        var service = new NotificationService(db);

        var result = await service.GetUnreadCountAsync("user-1");

        Assert.Equal(0, result.Count);
    }

    // ---------- #75 mark one as read ----------

    [Fact]
    public async Task MarkAsReadAsync_MarksMine_AndIsIdempotent()
    {
        await using var db = TestSupport.CreateDbContext();
        var notification = Add(db, "user-1");
        await db.SaveChangesAsync();

        var service = new NotificationService(db);

        var first = await service.MarkAsReadAsync("user-1", notification.Id);
        var second = await service.MarkAsReadAsync("user-1", notification.Id);

        Assert.True(first.IsRead);
        Assert.True(second.IsRead);
        Assert.NotNull(notification.ReadAt);
    }

    [Fact]
    public async Task MarkAsReadAsync_DropsTheUnreadCount()
    {
        await using var db = TestSupport.CreateDbContext();
        var notification = Add(db, "user-1");
        await db.SaveChangesAsync();

        var service = new NotificationService(db);
        Assert.Equal(1, (await service.GetUnreadCountAsync("user-1")).Count);

        await service.MarkAsReadAsync("user-1", notification.Id);

        Assert.Equal(0, (await service.GetUnreadCountAsync("user-1")).Count);
    }

    [Fact]
    public async Task MarkAsReadAsync_ThrowsNotFound_ForAnotherUsersNotification()
    {
        await using var db = TestSupport.CreateDbContext();
        var notification = Add(db, "user-1");
        await db.SaveChangesAsync();

        var service = new NotificationService(db);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            service.MarkAsReadAsync("user-2", notification.Id));

        Assert.False(notification.IsRead);
    }

    [Fact]
    public async Task MarkAsReadAsync_ThrowsNotFound_ForUnknownId()
    {
        await using var db = TestSupport.CreateDbContext();
        var service = new NotificationService(db);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            service.MarkAsReadAsync("user-1", Guid.NewGuid()));
    }
}
