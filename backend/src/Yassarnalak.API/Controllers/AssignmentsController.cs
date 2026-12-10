using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Yassarnalak.Application.Common.Models;
using Yassarnalak.Application.Features.Assignments;
using Yassarnalak.Application.Features.Assignments.DTOs;
using Yassarnalak.Domain.Enums;

namespace Yassarnalak.API.Controllers;

[ApiController]
[Route("api")]
public class AssignmentsController : ControllerBase
{
    private readonly IAssignmentService _assignmentService;

    public AssignmentsController(IAssignmentService assignmentService)
    {
        _assignmentService = assignmentService;
    }

    // The id of the logged-in user, from the JWT. The middleware turns this exception into a 401.
    private string CurrentUserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? throw new UnauthorizedAccessException("Invalid user identifier in token.");

    private string CurrentRole =>
        User.FindFirstValue(ClaimTypes.Role)
        ?? throw new UnauthorizedAccessException("Invalid role in token.");

    // #47
    [HttpPost("exercises/{id:guid}/assign")]
    [Authorize(Roles = "Specialist")]
    public async Task<IActionResult> Assign(
        Guid id,
        [FromBody] AssignExerciseDto dto,
        CancellationToken ct)
    {
        var created = await _assignmentService.AssignAsync(CurrentUserId, id, dto, ct);

        return StatusCode(
            StatusCodes.Status201Created,
            ApiResponse<List<AssignmentCreatedDto>>.Ok(created));
    }

    // #48
    [HttpGet("children/{childId}/assignments")]
    [Authorize(Roles = "Parent,Specialist,Doctor,Child")]
    public async Task<IActionResult> GetForChild(
        string childId,
        [FromQuery] AssignmentStatus? status,
        CancellationToken ct)
    {
        var assignments = await _assignmentService.GetForChildAsync(
            CurrentUserId,
            CurrentRole,
            childId,
            status,
            ct);

        return Ok(ApiResponse<List<ChildAssignmentDto>>.Ok(assignments));
    }

    [HttpGet("assignments/{assignmentId:guid}")]
    [Authorize(Roles = "Parent,Specialist,Doctor,Child")]
    public async Task<IActionResult> GetDetail(
        Guid assignmentId,
        CancellationToken ct)
    {
        var detail = await _assignmentService.GetDetailAsync(
            CurrentUserId,
            CurrentRole,
            assignmentId,
            ct);

        return Ok(ApiResponse<ChildAssignmentDetailDto>.Ok(detail));
    }

    [HttpPost("assignments/{assignmentId:guid}/submit")]
    [Authorize(Roles = "Child,Parent")]
    public async Task<IActionResult> Submit(
        Guid assignmentId,
        CancellationToken ct)
    {
        var result = await _assignmentService.SubmitAsync(
            CurrentUserId,
            CurrentRole,
            assignmentId,
            ct);

        return Ok(ApiResponse<SubmitAssignmentResultDto>.Ok(result));
    }
}
