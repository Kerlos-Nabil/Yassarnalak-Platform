using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Yassarnalak.Application.Common;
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
        try
        {
            var result = await _adminService.GetProfessionalsAsync(status, page, pageSize, cancellationToken);
            return Ok(ApiResponse<PagedResult<ProfessionalSummaryDto>>.SuccessResponse(result));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ApiResponse<object>.FailureResponse(ex.Message));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<object>.FailureResponse(ex.Message));
        }
    }


    [HttpPost("professionals/{id}/approve")]
    public async Task<IActionResult> ApproveProfessional(
        [FromRoute] string id,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var adminId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(adminId))
            {
                return Unauthorized(ApiResponse<object?>.FailureResponse("Admin identifier not found in token."));
            }

            await _adminService.ApproveProfessionalAsync(adminId, id, cancellationToken);
            return Ok(ApiResponse<object?>.SuccessResponse(null, "Professional approved successfully."));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ApiResponse<object?>.FailureResponse(ex.Message));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<object?>.FailureResponse(ex.Message));
        }
    }

    [HttpPost("professionals/{id}/reject")]
    public async Task<IActionResult> RejectProfessional(
        [FromRoute] string id,
        [FromBody] RejectProfessionalDto dto,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var adminId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(adminId))
            {
                return Unauthorized(ApiResponse<object?>.FailureResponse("Admin identifier not found in token."));
            }

            await _adminService.RejectProfessionalAsync(adminId, id, dto.Reason, cancellationToken);
            return Ok(ApiResponse<object?>.SuccessResponse(null, "Professional rejected successfully."));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ApiResponse<object?>.FailureResponse(ex.Message));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ApiResponse<object?>.FailureResponse(ex.Message));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<object?>.FailureResponse(ex.Message));
        }
    }

    [HttpPost("users/{id}/disable")]
    public async Task<IActionResult> DisableUser(
    [FromRoute] string id,
    [FromBody] DisableUserDto dto,
    CancellationToken cancellationToken = default)
    {
        try
        {
            var adminId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(adminId))
            {
                return Unauthorized(ApiResponse<object?>.FailureResponse("Admin identifier not found in token."));
            }

            await _adminService.DisableUserAsync(adminId, id, dto.Reason, cancellationToken);
            return Ok(ApiResponse<object?>.SuccessResponse(null, "User disabled successfully."));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ApiResponse<object?>.FailureResponse(ex.Message));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ApiResponse<object?>.FailureResponse(ex.Message));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponse<object?>.FailureResponse(ex.Message));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<object?>.FailureResponse(ex.Message));
        }
    }

    [HttpPost("users/{id}/enable")]
    public async Task<IActionResult> EnableUser(
        [FromRoute] string id,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var adminId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(adminId))
            {
                return Unauthorized(ApiResponse<object?>.FailureResponse("Admin identifier not found in token."));
            }

            await _adminService.EnableUserAsync(adminId, id, cancellationToken);
            return Ok(ApiResponse<object?>.SuccessResponse(null, "User enabled successfully."));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ApiResponse<object?>.FailureResponse(ex.Message));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<object?>.FailureResponse(ex.Message));
        }
    }



    [HttpGet("analytics/overview")]
    public async Task<IActionResult> GetAnalyticsOverview(CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await _adminService.GetAnalyticsOverviewAsync(cancellationToken);
            return Ok(ApiResponse<AdminAnalyticsOverviewDto>.SuccessResponse(result));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<object?>.FailureResponse(ex.Message));
        }
    }




    [HttpGet("analytics/timeseries")]
    public async Task<IActionResult> GetAnalyticsTimeseries(
    [FromQuery] string metric,
    [FromQuery] DateTimeOffset? from = null,
    [FromQuery] DateTimeOffset? to = null,
    CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await _adminService.GetAnalyticsTimeseriesAsync(metric, from, to, cancellationToken);
            return Ok(ApiResponse<AdminAnalyticsTimeseriesDto>.SuccessResponse(result));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ApiResponse<object?>.FailureResponse(ex.Message));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<object?>.FailureResponse(ex.Message));
        }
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
        try
        {
            var result = await _adminService.GetUsersAsync(role, isActive, status, search, page, pageSize, cancellationToken);
            return Ok(ApiResponse<PagedResult<AdminUserDto>>.SuccessResponse(result));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ApiResponse<object?>.FailureResponse(ex.Message));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<object?>.FailureResponse(ex.Message));
        }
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
        try
        {
            var result = await _adminService.GetAuditLogsAsync(adminId, action, from, to, page, pageSize, cancellationToken);
            return Ok(ApiResponse<PagedResult<AuditLogDto>>.SuccessResponse(result));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ApiResponse<object?>.FailureResponse(ex.Message));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<object?>.FailureResponse(ex.Message));
        }
    }

    [HttpPut("users/{userId}/role/{role}")]
    public async Task<IActionResult> UpdateUserRole(
    string userId,
    string role,
    CancellationToken cancellationToken)
    {
        var adminId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(adminId))
        {
            return Unauthorized();
        }

        try
        {
            await _adminService.UpdateUserRoleAsync(adminId, userId, role, cancellationToken);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ApiResponse<object?>.FailureResponse(ex.Message));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ApiResponse<object?>.FailureResponse(ex.Message));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponse<object?>.FailureResponse(ex.Message));
        }
    }

}