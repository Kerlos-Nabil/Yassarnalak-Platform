using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Yassarnalak.Application.Common.Models;
using Yassarnalak.Application.Features.Leaderboard;
using Yassarnalak.Application.Features.Leaderboard.DTOs;

namespace Yassarnalak.API.Controllers;

[ApiController]
[Route("api/leaderboard")]
[Authorize]
public class LeaderboardController : ControllerBase
{
    private readonly ILeaderboardService _leaderboardService;

    public LeaderboardController(ILeaderboardService leaderboardService)
    {
        _leaderboardService = leaderboardService;
    }

    private string CurrentUserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? throw new UnauthorizedAccessException("Invalid user identifier in token.");

    private string CurrentRole =>
        User.FindFirstValue(ClaimTypes.Role)
        ?? throw new UnauthorizedAccessException("Invalid role in token.");

    [HttpGet]
    public async Task<IActionResult> GetLeaderboard(
        [FromQuery] int limit = LeaderboardService.DefaultTopLimit,
        CancellationToken ct = default)
    {
        var result = await _leaderboardService.GetLeaderboardAsync(
            CurrentUserId,
            CurrentRole,
            limit,
            ct);

        return Ok(ApiResponse<LeaderboardResponseDto>.Ok(result));
    }
}
