using Microsoft.EntityFrameworkCore;
using Yassarnalak.Application.Features.Leaderboard.DTOs;
using Yassarnalak.Application.Interfaces;
using Yassarnalak.Infrastructure.Persistence.Context;

namespace Yassarnalak.Infrastructure.Repositories;

public class LeaderboardRepository : ILeaderboardRepository
{
    private readonly ApplicationDbContext _context;

    public LeaderboardRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<LeaderboardEntryDto>> GetTopChildrenAsync(
        int limit,
        CancellationToken cancellationToken = default)
    {
        var rows = await _context.Children
            .AsNoTracking()
            .Where(c => c.IsActive)
            .OrderByDescending(c => c.Points)
            .ThenByDescending(c => c.CurrentStreak)
            .ThenByDescending(c => c.LongestStreak)
            .ThenBy(c => c.FullName)
            .ThenBy(c => c.Id)
            .Take(limit)
            .Select(c => new LeaderboardEntryDto
            {
                ChildId = c.Id,
                DisplayName = c.Nickname != null && c.Nickname != "" ? c.Nickname : c.FullName,
                Avatar = c.Avatar,
                Points = c.Points,
                CurrentStreak = c.CurrentStreak,
                LongestStreak = c.LongestStreak
            })
            .ToListAsync(cancellationToken);

        for (var i = 0; i < rows.Count; i++)
        {
            rows[i].Rank = i + 1;
        }

        return rows;
    }

    public async Task<LeaderboardEntryDto?> GetChildRankAsync(
        string childId,
        CancellationToken cancellationToken = default)
    {
        var target = await _context.Children
            .AsNoTracking()
            .Where(c => c.IsActive && c.Id == childId)
            .Select(c => new
            {
                c.Id,
                c.FullName,
                DisplayName = c.Nickname != null && c.Nickname != "" ? c.Nickname : c.FullName,
                c.Avatar,
                c.Points,
                c.CurrentStreak,
                c.LongestStreak
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (target is null)
        {
            return null;
        }

        var aheadCount = await _context.Children
            .AsNoTracking()
            .Where(c => c.IsActive && (
                c.Points > target.Points
                || (c.Points == target.Points && (
                    c.CurrentStreak > target.CurrentStreak
                    || (c.CurrentStreak == target.CurrentStreak && (
                        c.LongestStreak > target.LongestStreak
                        || (c.LongestStreak == target.LongestStreak && (
                            string.Compare(c.FullName, target.FullName) < 0
                            || (c.FullName == target.FullName && string.Compare(c.Id, target.Id) < 0)))))))))
            .CountAsync(cancellationToken);

        return new LeaderboardEntryDto
        {
            Rank = aheadCount + 1,
            ChildId = target.Id,
            DisplayName = target.DisplayName,
            Avatar = target.Avatar,
            Points = target.Points,
            CurrentStreak = target.CurrentStreak,
            LongestStreak = target.LongestStreak
        };
    }

    public Task<int> CountActiveChildrenAsync(CancellationToken cancellationToken = default) =>
        _context.Children
            .AsNoTracking()
            .CountAsync(c => c.IsActive, cancellationToken);
}
