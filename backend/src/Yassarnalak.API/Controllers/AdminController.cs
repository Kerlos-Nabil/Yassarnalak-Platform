using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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
}