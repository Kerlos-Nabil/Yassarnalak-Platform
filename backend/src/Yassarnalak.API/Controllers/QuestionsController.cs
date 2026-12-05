using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Yassarnalak.Application.Common.Models;
using Yassarnalak.Application.Features.Community;
using Yassarnalak.Application.Features.Community.DTOs;

namespace Yassarnalak.API.Controllers;

[ApiController]
[Route("api/questions")]
[Authorize]
public class QuestionsController : ControllerBase
{
    private readonly ICommunityQuestionService _service;

    public QuestionsController(ICommunityQuestionService service)
    {
        _service = service;
    }

    // #1 Submit Question (Parent only)
    [HttpPost]
    [Authorize(Roles = "Parent")]
    public async Task<IActionResult> SubmitQuestion(
        [FromBody] SubmitQuestionRequestDto dto,
        CancellationToken ct)
    {
        var userId = RequireUserId();
        var created = await _service.SubmitQuestionAsync(userId, dto, ct);
        return Created($"/api/questions/{created.Id}",
            ApiResponse<MyQuestionDto>.Ok(created, "Question submitted successfully."));
    }

    // #2 Get My Questions (Parent only)
    [HttpGet("mine")]
    [Authorize(Roles = "Parent")]
    public async Task<IActionResult> GetMyQuestions(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 12,
        CancellationToken ct = default)
    {
        var userId = RequireUserId();
        var result = await _service.GetMyQuestionsAsync(userId, page, pageSize, ct);
        return Ok(ApiResponse<PagedResult<MyQuestionDto>>.Ok(result));
    }

    // #3 Get Incoming Questions (Verified Specialist only)
    [HttpGet("open")]
    [Authorize(Roles = "Specialist")]
    public async Task<IActionResult> GetOpenQuestions(
        [FromQuery] string? category = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 12,
        CancellationToken ct = default)
    {
        var userId = RequireUserId();
        var result = await _service.GetOpenQuestionsAsync(userId, category, page, pageSize, ct);
        return Ok(ApiResponse<PagedResult<SpecialistQuestionDto>>.Ok(result));
    }

    // #6 Get My Answered Questions (Verified Specialist only)
    [HttpGet("answered/mine")]
    [Authorize(Roles = "Specialist")]
    public async Task<IActionResult> GetMyAnsweredQuestions(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 12,
        CancellationToken ct = default)
    {
        var userId = RequireUserId();
        var result = await _service.GetMyAnsweredQuestionsAsync(userId, page, pageSize, ct);
        return Ok(ApiResponse<PagedResult<SpecialistQuestionDto>>.Ok(result));
    }

    // #4 Get Question Details (Original Parent or Verified Specialist)
    [HttpGet("{id}")]
    [Authorize(Roles = "Parent,Specialist")]
    public async Task<IActionResult> GetQuestionDetails(string id, CancellationToken ct)
    {
        var userId = RequireUserId();
        var role = User.FindFirstValue(ClaimTypes.Role);
        var details = await _service.GetQuestionDetailsAsync(userId, role, id, ct);
        return Ok(ApiResponse<QuestionDetailsDto>.Ok(details));
    }

    // #5 Submit Answer (Verified Specialist only)
    [HttpPost("{id}/answers")]
    [Authorize(Roles = "Specialist")]
    public async Task<IActionResult> SubmitAnswer(
        string id,
        [FromBody] SubmitAnswerRequestDto dto,
        CancellationToken ct)
    {
        var userId = RequireUserId();
        var updated = await _service.SubmitAnswerAsync(userId, id, dto, ct);
        return Created($"/api/questions/{id}",
            ApiResponse<SpecialistQuestionDto>.Ok(updated, "Answer submitted successfully."));
    }

    // #7 Publish Question (Verified Specialist only)
    [HttpPost("{id}/publish")]
    [Authorize(Roles = "Specialist")]
    public async Task<IActionResult> PublishQuestion(string id, CancellationToken ct)
    {
        var userId = RequireUserId();
        var published = await _service.PublishQuestionAsync(userId, id, ct);
        return Ok(ApiResponse<SpecialistQuestionDto>.Ok(published, "Question published to community."));
    }

    private string RequireUserId() =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? throw new UnauthorizedAccessException("Invalid user identifier in token.");
}
