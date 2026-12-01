
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Yassarnalak.Application.DTOs;
using Yassarnalak.Application.Interfaces;

namespace Yassarnalak.API.Controllers;

[ApiController]
[Route("api/children")]
[Authorize]
public class ChildrenController : ControllerBase
{
    private readonly IChildService _service;

    public ChildrenController(IChildService service)
    {
        _service = service;
    }

    // Endpoint 18: Link a Professional
    [HttpPost("{childId}/links")]
    public async Task<IActionResult> LinkProfessional(
        string childId,
        [FromBody] CreateChildProfessionalLinkDto dto)
    {
        var parentId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(parentId))
            return Unauthorized();

        try
        {
            var result = await _service.CreateProfessionalLinkAsync(
                childId, parentId, dto);

            if (result == null)
                return NotFound(new { message = "Child not found." });

            return CreatedAtAction(
                nameof(GetChildLinks),
                new { childId },
                result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    // Endpoint 19: List Links of a Child
    [HttpGet("{childId}/links")]
    public async Task<IActionResult> GetChildLinks(string childId)
    {
        var parentId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(parentId))
            return Unauthorized();

        var result = await _service.GetChildLinksAsync(childId, parentId);

        return Ok(result);
    }

    // Endpoint 20: End a Link
    [HttpDelete("{childId}/links/{linkId}")]
    public async Task<IActionResult> EndProfessionalLink(
        string childId,
        string linkId)
    {
        var parentId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(parentId))
            return Unauthorized();

        var result = await _service.EndProfessionalLinkAsync(
            childId, linkId, parentId);

        if (!result)
            return NotFound(new { message = "Active link not found." });

        return Ok(new { message = "Link ended successfully." });
    }
}
