using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Yassarnalak.Application.Common.Models;
using Yassarnalak.Application.Features.Assignments;
using Yassarnalak.Application.Features.Assignments.DTOs;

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
}
