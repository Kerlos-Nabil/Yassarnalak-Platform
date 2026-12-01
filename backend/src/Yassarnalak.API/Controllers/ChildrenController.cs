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

    [HttpPost]
    public async Task<IActionResult> AddChild([FromBody] CreateChildDto dto)
    {
        try
        {
            var child = await _childService.CreateChildAsync(dto);
            return Created($"/api/children/{child.Id}", child);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }
}