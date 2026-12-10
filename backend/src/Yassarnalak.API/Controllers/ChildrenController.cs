using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Yassarnalak.Application.Common.Models;
using Yassarnalak.Application.DTOs;
using Yassarnalak.Application.Interfaces;

namespace Yassarnalak.API.Controllers;

[ApiController]
[Route("api/children")]
[Authorize]
public class ChildrenController : ControllerBase
{
    private readonly IChildService _childService;

    public ChildrenController(IChildService childService)
    {
        _childService = childService;
    }

    // #8 Add child
    [HttpPost]
    [Authorize(Roles = "Parent")]
    public async Task<IActionResult> AddChild([FromBody] CreateChildDto dto, CancellationToken cancellationToken = default)
    {
        var child = await _childService.CreateChildAsync(dto, cancellationToken);
        return Created($"/api/children/{child.Id}", ApiResponse<ChildDto>.Ok(child));
    }

    // #9 List my children
    [HttpGet]
    [Authorize(Roles = "Parent")]
    public async Task<IActionResult> GetMyChildren(CancellationToken cancellationToken = default)
    {
        var children = await _childService.GetMyChildrenAsync(cancellationToken);
        return Ok(ApiResponse<List<ChildDto>>.Ok(children));
    }

    // List active children for Specialist / Doctor assignment
    [HttpGet("managed")]
    [Authorize(Roles = "Specialist,Doctor")]
    public async Task<IActionResult> GetManagedChildren(CancellationToken cancellationToken = default)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedAccessException("Invalid user identifier in token.");
        var children = await _childService.GetManagedChildrenAsync(userId, cancellationToken);
        return Ok(ApiResponse<List<ChildDto>>.Ok(children));
    }

    // #10 Child details
    [HttpGet("{id}")]
    [Authorize(Roles = "Parent")]
    public async Task<IActionResult> GetChild(string id, CancellationToken cancellationToken = default)
    {
        var child = await _childService.GetChildAsync(id, cancellationToken);
        return Ok(ApiResponse<ChildDto>.Ok(child));
    }

    // #11 Update child
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateChild(string id, [FromBody] UpdateChildDto dto, CancellationToken cancellationToken = default)
    {
        var child = await _childService.UpdateChildAsync(id, dto, cancellationToken);
        return Ok(ApiResponse<ChildDto>.Ok(child));
    }

    // #12 Deactivate child (soft delete)
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeactivateChild(string id, CancellationToken cancellationToken = default)
    {
        await _childService.DeactivateChildAsync(id, cancellationToken);
        return Ok(ApiResponse<object?>.Ok(null, "Child deactivated successfully."));
    }

    // #13 Reset child PIN
    [HttpPost("{id}/reset-pin")]
    public async Task<IActionResult> ResetPin(string id, [FromBody] ResetPinDto dto, CancellationToken cancellationToken = default)
    {
        await _childService.ResetPinAsync(id, dto, cancellationToken);
        return Ok(ApiResponse<object?>.Ok(null, "Child PIN reset successfully."));
    }
}