using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Yassarnalak.Application.Common.Models;
using Yassarnalak.Application.Features.Bookings;
using Yassarnalak.Application.Features.Bookings.DTOs;

namespace Yassarnalak.API.Controllers;

[ApiController]
[Route("api/doctors")]
public class DoctorsController : ControllerBase
{
    private readonly IDoctorDirectoryService _doctorService;

    public DoctorsController(IDoctorDirectoryService doctorService)
    {
        _doctorService = doctorService;
    }

    // List approved doctors for directory
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetDoctors(
        [FromQuery] string? governorate = null,
        [FromQuery] string? area = null,
        [FromQuery] string? specialty = null,
        [FromQuery] string? search = null,
        [FromQuery] string? sort = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 12,
        CancellationToken ct = default)
    {
        var result = await _doctorService.GetApprovedDoctorsAsync(
            governorate, area, specialty, search, sort, page, pageSize, ct);
        return Ok(ApiResponse<PagedResult<DoctorSummaryDto>>.Ok(result));
    }

    // Get approved doctor profile
    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetDoctor(string id, CancellationToken ct)
    {
        var doctor = await _doctorService.GetApprovedDoctorByIdAsync(id, ct);
        return Ok(ApiResponse<DoctorDetailDto>.Ok(doctor));
    }

    // Get upcoming working days & slot availability for a doctor
    [HttpGet("{id}/availability")]
    [AllowAnonymous]
    public async Task<IActionResult> GetAvailability(
        string id,
        [FromQuery] int days = 6,
        CancellationToken ct = default)
    {
        var availability = await _doctorService.GetDoctorAvailabilityAsync(id, days, ct);
        return Ok(ApiResponse<List<DoctorAvailabilityDayDto>>.Ok(availability));
    }

    // Get authenticated Doctor's own schedule & clinic info
    [HttpGet("me/schedule")]
    [Authorize(Roles = "Doctor")]
    public async Task<IActionResult> GetMySchedule(CancellationToken ct)
    {
        var doctorId = RequireUserId();
        var profile = await _doctorService.GetMyScheduleAsync(doctorId, ct);
        return Ok(ApiResponse<DoctorDetailDto>.Ok(profile));
    }

    // Update authenticated Doctor's own working days, slots, and clinic fee
    [HttpPut("me/schedule")]
    [Authorize(Roles = "Doctor")]
    public async Task<IActionResult> UpdateMySchedule(
        [FromBody] UpdateDoctorScheduleRequestDto dto,
        CancellationToken ct)
    {
        var doctorId = RequireUserId();
        var updated = await _doctorService.UpdateMyScheduleAsync(doctorId, dto, ct);
        return Ok(ApiResponse<DoctorDetailDto>.Ok(updated, "Schedule updated successfully."));
    }

    private string RequireUserId() =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? throw new UnauthorizedAccessException("Invalid user identifier in token.");
}
