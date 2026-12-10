using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Yassarnalak.Application.Common.Models;
using Yassarnalak.Application.Features.Bookings;
using Yassarnalak.Application.Features.Bookings.DTOs;
using Yassarnalak.Domain.Enums;

namespace Yassarnalak.API.Controllers;

[ApiController]
[Route("api/bookings")]
[Authorize]
public class BookingsController : ControllerBase
{
    private readonly IBookingService _bookingService;

    public BookingsController(IBookingService bookingService)
    {
        _bookingService = bookingService;
    }

    // Create Booking (Parent only)
    [HttpPost]
    [Authorize(Roles = "Parent")]
    public async Task<IActionResult> CreateBooking(
        [FromBody] CreateBookingRequestDto dto,
        CancellationToken ct)
    {
        var parentId = RequireUserId();
        var booking = await _bookingService.CreateBookingAsync(parentId, dto, ct);
        return Created($"/api/bookings/{booking.Id}",
            ApiResponse<BookingDto>.Ok(booking, "Booking confirmed successfully."));
    }

    // List Parent's own bookings
    [HttpGet("mine")]
    [Authorize(Roles = "Parent")]
    public async Task<IActionResult> GetMyBookings(
        [FromQuery] BookingStatus? status = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 12,
        CancellationToken ct = default)
    {
        var parentId = RequireUserId();
        var result = await _bookingService.GetMyBookingsAsync(parentId, status, page, pageSize, ct);
        return Ok(ApiResponse<PagedResult<BookingDto>>.Ok(result));
    }

    // List Verified Doctor's clinic bookings
    [HttpGet("doctor")]
    [Authorize(Roles = "Doctor")]
    public async Task<IActionResult> GetDoctorBookings(
        [FromQuery] BookingStatus? status = null,
        [FromQuery] DateOnly? date = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 12,
        CancellationToken ct = default)
    {
        var doctorId = RequireUserId();
        var result = await _bookingService.GetDoctorBookingsAsync(doctorId, status, date, page, pageSize, ct);
        return Ok(ApiResponse<PagedResult<BookingDto>>.Ok(result));
    }

    // Doctor dashboard booking counts summary
    [HttpGet("doctor/summary")]
    [Authorize(Roles = "Doctor")]
    public async Task<IActionResult> GetDoctorSummary(CancellationToken ct)
    {
        var doctorId = RequireUserId();
        var summary = await _bookingService.GetDoctorSummaryAsync(doctorId, ct);
        return Ok(ApiResponse<DoctorDashboardSummaryDto>.Ok(summary));
    }

    // Get booking details (booking's Parent or Doctor)
    [HttpGet("{id}")]
    [Authorize(Roles = "Parent,Doctor")]
    public async Task<IActionResult> GetBookingById(string id, CancellationToken ct)
    {
        var userId = RequireUserId();
        var role = User.FindFirstValue(ClaimTypes.Role);
        var booking = await _bookingService.GetBookingByIdAsync(userId, role, id, ct);
        return Ok(ApiResponse<BookingDto>.Ok(booking));
    }

    // Cancel confirmed booking (Parent or assigned Doctor)
    [HttpPatch("{id}/cancel")]
    [Authorize(Roles = "Parent,Doctor")]
    public async Task<IActionResult> CancelBooking(string id, CancellationToken ct)
    {
        var userId = RequireUserId();
        var role = User.FindFirstValue(ClaimTypes.Role);
        var updated = await _bookingService.CancelBookingAsync(userId, role, id, ct);
        return Ok(ApiResponse<BookingDto>.Ok(updated, "Booking cancelled successfully."));
    }

    // Mark confirmed booking as examined (Doctor only)
    [HttpPatch("{id}/examine")]
    [Authorize(Roles = "Doctor")]
    public async Task<IActionResult> MarkExamined(string id, CancellationToken ct)
    {
        var doctorId = RequireUserId();
        var updated = await _bookingService.MarkExaminedAsync(doctorId, id, ct);
        return Ok(ApiResponse<BookingDto>.Ok(updated, "Booking marked as examined."));
    }

    private string RequireUserId() =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? throw new UnauthorizedAccessException("Invalid user identifier in token.");
}
