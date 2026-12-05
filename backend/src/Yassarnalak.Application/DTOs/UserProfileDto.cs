namespace Yassarnalak.Application.DTOs;

public class UserProfileDto
{
    public string UserId { get; set; } = null!;

    public string FullName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string? PhoneNumber { get; set; }

    public string? Governorate { get; set; }

    public string? Area { get; set; }

    public string Status { get; set; } = null!;

    public string? VerificationStatus { get; set; }

    public string Role { get; set; } = null!;

    public DateTimeOffset CreatedAt { get; set; }
}
