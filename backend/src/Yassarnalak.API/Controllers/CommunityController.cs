using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Yassarnalak.Application.Common.Models;
using Yassarnalak.Application.Features.Community;
using Yassarnalak.Application.Features.Community.DTOs;

namespace Yassarnalak.API.Controllers;

[ApiController]
[Route("api/community")]
[Authorize]
public class CommunityController : ControllerBase
{
    private readonly ICommunityQuestionService _service;

    public CommunityController(ICommunityQuestionService service)
    {
        _service = service;
    }

    // #8 Get Communities (Parent or Verified Professional)
    [HttpGet("communities")]
    [Authorize(Roles = "Parent,Doctor,Specialist")]
    public async Task<IActionResult> GetCommunities(CancellationToken ct)
    {
        var userId = RequireUserId();
        var role = User.FindFirstValue(ClaimTypes.Role);
        var communities = await _service.GetCommunitiesAsync(userId, role, ct);
        return Ok(ApiResponse<List<CommunitySummaryDto>>.Ok(communities));
    }

    // #9 Get Public Community Feed (Published Questions + Answers only; Children forbidden)
    [HttpGet("questions")]
    [Authorize(Roles = "Parent,Specialist")]
    public async Task<IActionResult> GetPublicQuestions(
        [FromQuery] string? community = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 12,
        CancellationToken ct = default)
    {
        var userId = RequireUserId();
        var role = User.FindFirstValue(ClaimTypes.Role);
        var feed = await _service.GetPublicFeedAsync(userId, role, community, page, pageSize, ct);
        return Ok(ApiResponse<PagedResult<CommunityQuestionFeedItemDto>>.Ok(feed));
    }

    // #10 Like / Unlike Question (Parent only)
    [HttpPost("questions/{id}/like")]
    [Authorize(Roles = "Parent")]
    public async Task<IActionResult> ToggleLike(string id, CancellationToken ct)
    {
        var userId = RequireUserId();
        var result = await _service.ToggleLikeAsync(userId, id, ct);
        return Ok(ApiResponse<ToggleLikeResponseDto>.Ok(result));
    }

    private string RequireUserId() =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? throw new UnauthorizedAccessException("Invalid user identifier in token.");
}
