using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Yassarnalak.Application.Common.Models;
using Yassarnalak.Application.DTOs;
using Yassarnalak.Application.Interfaces;

namespace Yassarnalak.API.Controllers;

[ApiController]
[Route("api/children")]
[Authorize(Roles = "Parent")]
public class ChildrenController : ControllerBase
{
    private readonly IChildService _childService;

    public ChildrenController(IChildService childService)
    {
        _childService = childService;
    }

    // #8 Add child
    [HttpPost]
    public async Task<IActionResult> AddChild([FromBody] CreateChildDto dto)
    {
        var child = await _childService.CreateChildAsync(dto);
        return Created($"/api/children/{child.Id}", ApiResponse<ChildDto>.Ok(child));
    }

    // #9 List my children
    [HttpGet]
    public async Task<IActionResult> GetMyChildren()
    {
        var children = await _childService.GetMyChildrenAsync();
        return Ok(ApiResponse<List<ChildDto>>.Ok(children));
    }

    // #10 Child details
    [HttpGet("{id}")]
    public async Task<IActionResult> GetChild(string id)
    {
        var child = await _childService.GetChildAsync(id);
        return Ok(ApiResponse<ChildDto>.Ok(child));
    }

    // #11 Update child
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateChild(string id, [FromBody] UpdateChildDto dto)
    {
        var child = await _childService.UpdateChildAsync(id, dto);
        return Ok(ApiResponse<ChildDto>.Ok(child));
    }

    // #12 Deactivate child (soft delete)
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeactivateChild(string id)
    {
        await _childService.DeactivateChildAsync(id);
        return Ok(ApiResponse<object?>.Ok(null, "Child deactivated successfully."));
    }

    // #13 Reset child PIN
    [HttpPost("{id}/reset-pin")]
    public async Task<IActionResult> ResetPin(string id, [FromBody] ResetPinDto dto)
    {
        await _childService.ResetPinAsync(id, dto);
        return Ok(ApiResponse<object?>.Ok(null, "Child PIN reset successfully."));
    }
}