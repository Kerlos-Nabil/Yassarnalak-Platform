using Microsoft.AspNetCore.Mvc;
using Yassarnalak.Application.DTOs;
using Yassarnalak.Application.Interfaces;

namespace Yassarnalak.API.Controllers;

[ApiController]
[Route("api/children")]
// TODO (T1.1): add [Authorize(Policy = "ParentOnly")] once auth is merged.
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
        try
        {
            var child = await _childService.CreateChildAsync(dto);
            return Created($"/api/children/{child.Id}", child);
        }
        catch (Exception ex) when (IsHandled(ex))
        {
            return HandleError(ex);
        }
    }

    // #9 List my children
    [HttpGet]
    public async Task<IActionResult> GetMyChildren()
    {
        try
        {
            var children = await _childService.GetMyChildrenAsync();
            return Ok(children);
        }
        catch (Exception ex) when (IsHandled(ex))
        {
            return HandleError(ex);
        }
    }

    // #10 Child details
    [HttpGet("{id}")]
    public async Task<IActionResult> GetChild(string id)
    {
        try
        {
            var child = await _childService.GetChildAsync(id);
            return Ok(child);
        }
        catch (Exception ex) when (IsHandled(ex))
        {
            return HandleError(ex);
        }
    }

    // #11 Update child
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateChild(string id, [FromBody] UpdateChildDto dto)
    {
        try
        {
            var child = await _childService.UpdateChildAsync(id, dto);
            return Ok(child);
        }
        catch (Exception ex) when (IsHandled(ex))
        {
            return HandleError(ex);
        }
    }

    // #12 Deactivate child (soft delete)
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeactivateChild(string id)
    {
        try
        {
            await _childService.DeactivateChildAsync(id);
            return Ok(new { success = true });
        }
        catch (Exception ex) when (IsHandled(ex))
        {
            return HandleError(ex);
        }
    }

    // #13 Reset child PIN
    [HttpPost("{id}/reset-pin")]
    public async Task<IActionResult> ResetPin(string id, [FromBody] ResetPinDto dto)
    {
        try
        {
            await _childService.ResetPinAsync(id, dto);
            return Ok(new { success = true });
        }
        catch (Exception ex) when (IsHandled(ex))
        {
            return HandleError(ex);
        }
    }

    // ----- Error mapping -----

    private static bool IsHandled(Exception ex) =>
        ex is ArgumentException
            or KeyNotFoundException
            or InvalidOperationException
            or UnauthorizedAccessException;

    private IActionResult HandleError(Exception ex) => ex switch
    {
        ArgumentException => BadRequest(new { message = ex.Message }),
        KeyNotFoundException => NotFound(new { message = ex.Message }),
        InvalidOperationException => Conflict(new { message = ex.Message }),
        UnauthorizedAccessException => Unauthorized(new { message = ex.Message }),
        _ => StatusCode(500, new { message = "Unexpected error." })
    };
}