using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Yassarnalak.Application.Common.Models;
using Yassarnalak.Application.DTOs;
using Yassarnalak.Application.Interfaces;

namespace Yassarnalak.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IParentService _parentService;
    private readonly IDoctorService _doctorService;
    private readonly ISpecialistService _specialistService;

    public AuthController(
        IAuthService authService,
        IParentService parentService,
        IDoctorService doctorService,
        ISpecialistService specialistService)
    {
        _authService = authService;
        _parentService = parentService;
        _doctorService = doctorService;
        _specialistService = specialistService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var response = await _authService.LoginAsync(dto);
        return Ok(ApiResponse<AuthResponseDto>.Ok(response));
    }

    [HttpPost("register/parent")]
    public async Task<IActionResult> RegisterParent([FromBody] CreateParentDto dto)
    {
        await _parentService.RegisterParentAsync(dto);
        return Ok(ApiResponse<object?>.Ok(null, "Parent registered successfully."));
    }

    [HttpPost("register/doctor")]
    public async Task<IActionResult> RegisterDoctor([FromBody] CreateDoctorDto dto)
    {
        await _doctorService.CreateDoctorAsync(dto);
        return Ok(ApiResponse<object?>.Ok(null, "Doctor registered successfully."));
    }

    [HttpPost("register/specialist")]
    public async Task<IActionResult> RegisterSpecialist([FromBody] CreateSpecialistDto dto)
    {
        await _specialistService.RegisterSpecialistAsync(dto);
        return Ok(ApiResponse<object?>.Ok(null, "Specialist registered successfully."));
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> GetCurrentUser()
    {
        var userId = RequireUserId();
        var profile = await _authService.GetCurrentUserAsync(userId);
        return Ok(ApiResponse<UserProfileDto>.Ok(profile));
    }

    [Authorize]
    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
    {
        var userId = RequireUserId();
        await _authService.ChangePasswordAsync(userId, dto);
        return Ok(ApiResponse<object?>.Ok(null, "Password changed successfully."));
    }

    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto dto)
    {
        await _authService.ForgotPasswordAsync(dto);
        return Ok(ApiResponse<object?>.Ok(null, "If an account with that email exists, a password reset link has been sent."));
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto dto)
    {
        await _authService.ResetPasswordAsync(dto);
        return Ok(ApiResponse<object?>.Ok(null, "Password has been reset successfully."));
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        var userId = RequireUserId();
        await _authService.LogoutAsync(userId);
        return Ok(ApiResponse<object?>.Ok(null, "Logged out successfully."));
    }

    private string RequireUserId() =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? throw new UnauthorizedAccessException("Invalid user identifier in token.");
}
