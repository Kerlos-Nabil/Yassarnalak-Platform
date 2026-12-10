using Microsoft.Extensions.Configuration;
using Yassarnalak.Application.DTOs;
using Yassarnalak.Application.Interfaces;
using Yassarnalak.Domain.Entities;
using Yassarnalak.Domain.Enums;

namespace Yassarnalak.Application.Services;

public class AuthService : IAuthService
{
    private readonly IIdentityService _identityService;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly IPasswordResetNotifier _passwordResetNotifier;
    private readonly IConfiguration _configuration;

    public AuthService(
        IIdentityService identityService,
        IJwtTokenGenerator jwtTokenGenerator,
        IPasswordResetNotifier passwordResetNotifier,
        IConfiguration configuration)
    {
        _identityService = identityService;
        _jwtTokenGenerator = jwtTokenGenerator;
        _passwordResetNotifier = passwordResetNotifier;
        _configuration = configuration;
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto, CancellationToken cancellationToken = default)
    {
        var user = await _identityService.FindByEmailOrUserNameAsync(dto.EmailOrUserName, cancellationToken);

        if (user == null || !await _identityService.CheckPasswordAsync(user, dto.Password, cancellationToken))
        {
            throw new UnauthorizedAccessException("Invalid email/username or password.");
        }

        if (!user.IsActive || user.Status != UserStatus.Active)
        {
            throw new UnauthorizedAccessException("This account is inactive or disabled.");
        }

        var roles = await _identityService.GetRolesAsync(user, cancellationToken);
        var token = _jwtTokenGenerator.GenerateToken(user, roles);

        var expiryDays = int.TryParse(_configuration["Jwt:ExpiryDays"], out var days) && days > 0 ? days : 7;
        var expiresAt = DateTime.UtcNow.AddDays(expiryDays);

        return new AuthResponseDto
        {
            UserId = user.Id,
            FullName = user.FullName,
            Email = user.Email ?? string.Empty,
            Role = roles.FirstOrDefault() ?? "User",
            Token = token,
            ExpiresAt = expiresAt
        };
    }

    public async Task<UserProfileDto> GetCurrentUserAsync(string userId, CancellationToken cancellationToken = default)
    {
        var user = await _identityService.FindByIdAsync(userId, cancellationToken)
            ?? throw new KeyNotFoundException("User not found.");

        var roles = await _identityService.GetRolesAsync(user, cancellationToken);

        string? verificationStatus = user switch
        {
            Doctor doctor => doctor.VerificationStatus.ToString().ToLowerInvariant(),
            Specialist specialist => specialist.VerificationStatus.ToString().ToLowerInvariant(),
            _ => null
        };

        var profile = new UserProfileDto
        {
            UserId = user.Id,
            FullName = user.FullName,
            Email = user.Email ?? string.Empty,
            PhoneNumber = user.PhoneNumber,
            Governorate = user.Governorate,
            Area = user.Area,
            Status = user.Status.ToString().ToLower(),
            VerificationStatus = verificationStatus,
            Role = roles.FirstOrDefault() ?? "User",
            CreatedAt = user.CreatedAt
        };

        if (user is Doctor doc)
        {
            profile.Specialty = doc.Specialty;
            profile.LicenseNo = doc.LicenseNo;
            profile.ClinicName = doc.ClinicName ?? doc.Workplace;
            profile.Workplace = doc.Workplace ?? doc.ClinicName;
            profile.ClinicAddress = doc.ClinicAddress;
            profile.ExperienceYears = doc.ExperienceYears;
            profile.Bio = doc.Bio;
            profile.Price = doc.Price;
        }
        else if (user is Specialist spec)
        {
            profile.Specialty = spec.Specialization;
            profile.LicenseNo = spec.LicenseNo;
            profile.ClinicName = spec.Workplace;
            profile.Workplace = spec.Workplace;
            profile.ExperienceYears = spec.ExperienceYears;
            profile.Bio = spec.Bio;
        }
        else if (user is Child child)
        {
            profile.Username = child.UserName;
            profile.BirthDate = child.BirthDate;
            profile.AgeText = CalculateChildAgeText(child.BirthDate);
            profile.LearningDifficulty = child.LearningDifficulty.ToString().ToLowerInvariant();
            profile.Points = child.Points;
            profile.CurrentStreak = child.CurrentStreak;
            profile.LongestStreak = child.LongestStreak;
            profile.Avatar = child.Avatar;
        }

        return profile;
    }

    private static string CalculateChildAgeText(DateOnly birthDate)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var months = (today.Year - birthDate.Year) * 12 + today.Month - birthDate.Month;
        if (today.Day < birthDate.Day) months--;
        if (months < 0) months = 0;

        return $"{months / 12} سنوات و {months % 12} شهور";
    }

    public async Task ChangePasswordAsync(string userId, ChangePasswordDto dto, CancellationToken cancellationToken = default)
    {
        var user = await _identityService.FindByIdAsync(userId, cancellationToken)
            ?? throw new KeyNotFoundException("User not found.");

        await _identityService.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword, cancellationToken);
    }

    public async Task ForgotPasswordAsync(ForgotPasswordDto dto, CancellationToken cancellationToken = default)
    {
        var user = await _identityService.FindByEmailAsync(dto.Email, cancellationToken);
        if (user == null || !user.IsActive || user.Status != UserStatus.Active || string.IsNullOrWhiteSpace(user.Email))
        {
            return;
        }

        var token = await _identityService.GeneratePasswordResetTokenAsync(user, cancellationToken);
        await _passwordResetNotifier.SendResetTokenAsync(user.Email, token, cancellationToken);
    }

    public async Task ResetPasswordAsync(ResetPasswordDto dto, CancellationToken cancellationToken = default)
    {
        var user = await _identityService.FindByEmailAsync(dto.Email, cancellationToken)
            ?? throw new KeyNotFoundException("User with this email does not exist.");

        await _identityService.ResetPasswordAsync(user, dto.Token, dto.NewPassword, cancellationToken);
    }

    public async Task LogoutAsync(string userId, CancellationToken cancellationToken = default)
    {
        var user = await _identityService.FindByIdAsync(userId, cancellationToken);
        if (user != null)
        {
            await _identityService.UpdateSecurityStampAsync(user, cancellationToken);
        }
    }
}
