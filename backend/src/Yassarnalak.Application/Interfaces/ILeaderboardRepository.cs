using Yassarnalak.Application.Features.Leaderboard.DTOs;

namespace Yassarnalak.Application.Interfaces;

public interface ILeaderboardRepository
{
    Task<List<LeaderboardEntryDto>> GetTopChildrenAsync(int limit, CancellationToken cancellationToken = default);

    Task<LeaderboardEntryDto?> GetChildRankAsync(string childId, CancellationToken cancellationToken = default);

    Task<int> CountActiveChildrenAsync(CancellationToken cancellationToken = default);
}
