using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Yassarnalak.Application.Common.Models;
using Yassarnalak.Application.DTOs;
using Yassarnalak.Application.Interfaces;

namespace Yassarnalak.API.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly IAdminService _adminService;

    public AdminController(IAdminService adminService)
    {
        _adminService = adminService;
    }

    [HttpGet("professionals")]
    public async Task<IActionResult> GetProfessionals(
        [FromQuery] string? status = "pending",
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 12,
        CancellationToken cancellationToken = default)
    {
        var result = await _adminService.GetProfessionalsAsync(status, page, pageSize, cancellationToken);
        return Ok(ApiResponse<PagedResult<ProfessionalSummaryDto>>.Ok(result));
    }

    [HttpPost("professionals/{id}/approve")]
    public async Task<IActionResult> ApproveProfessional(
        [FromRoute] string id,
        CancellationToken cancellationToken = default)
    {
        var adminId = RequireAdminId();
        await _adminService.ApproveProfessionalAsync(adminId, id, cancellationToken);
        return Ok(ApiResponse<object?>.Ok(null, "Professional approved successfully."));
    }

    [HttpPost("professionals/{id}/reject")]
    public async Task<IActionResult> RejectProfessional(
        [FromRoute] string id,
        [FromBody] RejectProfessionalDto dto,
        CancellationToken cancellationToken = default)
    {
        var adminId = RequireAdminId();
        await _adminService.RejectProfessionalAsync(adminId, id, dto.Reason, cancellationToken);
        return Ok(ApiResponse<object?>.Ok(null, "Professional rejected successfully."));
    }

    [HttpPost("users/{id}/disable")]
    public async Task<IActionResult> DisableUser(
        [FromRoute] string id,
        [FromBody] DisableUserDto dto,
        CancellationToken cancellationToken = default)
    {
        var adminId = RequireAdminId();
        await _adminService.DisableUserAsync(adminId, id, dto.Reason, cancellationToken);
        return Ok(ApiResponse<object?>.Ok(null, "User disabled successfully."));
    }

    [HttpPost("users/{id}/enable")]
    public async Task<IActionResult> EnableUser(
        [FromRoute] string id,
        CancellationToken cancellationToken = default)
    {
        var adminId = RequireAdminId();
        await _adminService.EnableUserAsync(adminId, id, cancellationToken);
        return Ok(ApiResponse<object?>.Ok(null, "User enabled successfully."));
    }

    [HttpGet("analytics/overview")]
    public async Task<IActionResult> GetAnalyticsOverview(CancellationToken cancellationToken = default)
    {
        var result = await _adminService.GetAnalyticsOverviewAsync(cancellationToken);
        return Ok(ApiResponse<AdminAnalyticsOverviewDto>.Ok(result));
    }

    [HttpGet("analytics/timeseries")]
    public async Task<IActionResult> GetAnalyticsTimeseries(
        [FromQuery] string metric,
        [FromQuery] DateTimeOffset? from = null,
        [FromQuery] DateTimeOffset? to = null,
        CancellationToken cancellationToken = default)
    {
        var result = await _adminService.GetAnalyticsTimeseriesAsync(metric, from, to, cancellationToken);
        return Ok(ApiResponse<AdminAnalyticsTimeseriesDto>.Ok(result));
    }

    [HttpGet("users")]
    public async Task<IActionResult> GetUsers(
        [FromQuery] string? role = null,
        [FromQuery] bool? isActive = null,
        [FromQuery] string? status = null,
        [FromQuery] string? search = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 12,
        CancellationToken cancellationToken = default)
    {
        var result = await _adminService.GetUsersAsync(role, isActive, status, search, page, pageSize, cancellationToken);
        return Ok(ApiResponse<PagedResult<AdminUserDto>>.Ok(result));
    }

    [HttpGet("audit-logs")]
    public async Task<IActionResult> GetAuditLogs(
        [FromQuery] string? action = null,
        [FromQuery] string? adminId = null,
        [FromQuery] DateTimeOffset? from = null,
        [FromQuery] DateTimeOffset? to = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await _adminService.GetAuditLogsAsync(adminId, action, from, to, page, pageSize, cancellationToken);
        return Ok(ApiResponse<PagedResult<AuditLogDto>>.Ok(result));
    }

    [HttpPut("users/{userId}/role/{role}")]
    public async Task<IActionResult> UpdateUserRole(
        string userId,
        string role,
        CancellationToken cancellationToken)
    {
        var adminId = RequireAdminId();
        await _adminService.UpdateUserRoleAsync(adminId, userId, role, cancellationToken);
        return NoContent();
    }

    private string RequireAdminId() =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? throw new UnauthorizedAccessException("Admin identifier not found in token.");
}