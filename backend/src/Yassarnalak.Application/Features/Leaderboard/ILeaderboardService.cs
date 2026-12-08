using Yassarnalak.Application.Features.Leaderboard.DTOs;

namespace Yassarnalak.Application.Features.Leaderboard;

public interface ILeaderboardService
{
    Task<LeaderboardResponseDto> GetLeaderboardAsync(
        string callerId,
        string callerRole,
        int limit = 20,
        CancellationToken ct = default);
}
