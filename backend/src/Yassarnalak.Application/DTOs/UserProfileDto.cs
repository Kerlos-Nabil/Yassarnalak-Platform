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

    public string? Specialty { get; set; }

    public string? LicenseNo { get; set; }

    public string? ClinicName { get; set; }

    public string? Workplace { get; set; }

    public string? ClinicAddress { get; set; }

    public short? ExperienceYears { get; set; }

    public string? Bio { get; set; }

    public decimal? Price { get; set; }

    public string? Username { get; set; }

    public DateOnly? BirthDate { get; set; }

    public string? AgeText { get; set; }

    public string? LearningDifficulty { get; set; }

    public int? Points { get; set; }

    public int? CurrentStreak { get; set; }

    public int? LongestStreak { get; set; }

    public string? Avatar { get; set; }
}
