




using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Yassarnalak.Application.DTOs;
using Yassarnalak.Application.Interfaces;

[ApiController]
[Route("api/professionals")]
public class ProfessionalsController : ControllerBase
{
    private readonly IProfessionalService _service;

    public ProfessionalsController(IProfessionalService service)
    {
        _service = service;
    }

    // Endpoint 14: List Professionals
    [HttpGet]
    public async Task<IActionResult> GetProfessionals(
        [FromQuery] ProfessionalQueryDto query)
    {
        var result = await _service.GetProfessionalsAsync(query);
        return Ok(result);
    }

    // Endpoint 15: Professional Profile
    [HttpGet("{id}")]
    public async Task<IActionResult> GetProfessionalById(string id)
    {
        var result = await _service.GetProfessionalByIdAsync(id);

        if (result == null)
            return NotFound(new { message = "Professional not found." });

        return Ok(result);
    }

    // Endpoint 16: Update My Profile
    [Authorize]
    [HttpPut("me")]
    public async Task<IActionResult> UpdateMyProfile(
        [FromBody] UpdateProfessionalDto dto)
    {
        var professionalId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(professionalId))
            return Unauthorized();

        var result = await _service.UpdateProfessionalAsync(professionalId, dto);

        if (!result)
            return NotFound(new { message = "Professional not found." });

        return Ok(new { message = "Profile updated successfully." });
    }

    // Endpoint 17: Get Professional Availability
    [HttpGet("{id}/availability")]
    public async Task<IActionResult> GetProfessionalAvailability(
        string id,
        [FromQuery] int days = 7)
    {
        if (days < 1 || days > 30)
        {
            return BadRequest(new
            {
                message = "Days must be between 1 and 30."
            });
        }

        var result = await _service.GetProfessionalAvailabilityAsync(id, days);

        if (result.Count == 0)
            return NotFound(new
            {
                message = "Professional not found or no availability found."
            });

        return Ok(result);
    }

    // Endpoint 21: Get My Linked Children
    [Authorize]
    [HttpGet("me/children")]
    public async Task<IActionResult> GetMyChildren()
    {
        var professionalId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(professionalId))
            return Unauthorized();

        var result = await _service.GetMyChildrenAsync(professionalId);

        return Ok(result);
    }
}
