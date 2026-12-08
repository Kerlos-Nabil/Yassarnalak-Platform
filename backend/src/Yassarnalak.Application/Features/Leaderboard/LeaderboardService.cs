using Yassarnalak.Application.Features.Leaderboard.DTOs;
using Yassarnalak.Application.Interfaces;

namespace Yassarnalak.Application.Features.Leaderboard;

public class LeaderboardService : ILeaderboardService
{
    public const int DefaultTopLimit = 20;
    public const int MaxTopLimit = 20;

    private readonly ILeaderboardRepository _leaderboard;
    private readonly IChildRepository _children;

    public LeaderboardService(
        ILeaderboardRepository leaderboard,
        IChildRepository children)
    {
        _leaderboard = leaderboard;
        _children = children;
    }

    public async Task<LeaderboardResponseDto> GetLeaderboardAsync(
        string callerId,
        string callerRole,
        int limit = DefaultTopLimit,
        CancellationToken ct = default)
    {
        var clampedLimit = Math.Clamp(limit, 1, MaxTopLimit);

        var entries = await _leaderboard.GetTopChildrenAsync(clampedLimit, ct);
        var totalRanked = entries.Count < clampedLimit
            ? entries.Count
            : await _leaderboard.CountActiveChildrenAsync(ct);

        var myChildren = await ResolveMyChildrenAsync(callerId, callerRole, entries, ct);

        return new LeaderboardResponseDto
        {
            TopThree = entries.Take(3).ToList(),
            Entries = entries,
            MyChildren = myChildren,
            TotalRankedChildren = totalRanked
        };
    }

    private async Task<List<LeaderboardEntryDto>> ResolveMyChildrenAsync(
        string callerId,
        string callerRole,
        List<LeaderboardEntryDto> topEntries,
        CancellationToken ct)
    {
        var targetIds = new List<string>();

        if (string.Equals(callerRole, "Child", StringComparison.OrdinalIgnoreCase))
        {
            targetIds.Add(callerId);
        }
        else if (string.Equals(callerRole, "Parent", StringComparison.OrdinalIgnoreCase))
        {
            var owned = await _children.GetActiveByParentAsync(callerId, ct);
            targetIds.AddRange(owned.Select(c => c.Id));
        }

        if (targetIds.Count == 0)
        {
            return new List<LeaderboardEntryDto>();
        }

        var topByChildId = topEntries.ToDictionary(e => e.ChildId, StringComparer.Ordinal);
        var result = new List<LeaderboardEntryDto>(targetIds.Count);

        foreach (var childId in targetIds)
        {
            if (topByChildId.TryGetValue(childId, out var existing))
            {
                existing.IsMine = true;
                result.Add(existing);
                continue;
            }

            var ranked = await _leaderboard.GetChildRankAsync(childId, ct);
            if (ranked is not null)
            {
                ranked.IsMine = true;
                result.Add(ranked);
            }
        }

        return result.OrderBy(e => e.Rank).ToList();
    }
}
