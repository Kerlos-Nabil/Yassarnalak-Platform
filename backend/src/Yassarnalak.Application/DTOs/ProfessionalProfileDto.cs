
namespace Yassarnalak.Application.DTOs;

public class ProfessionalProfileDto
{
    public string Id { get; set; } = null!;

    public string Kind { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string Specialty { get; set; } = null!;

    public string? Governorate { get; set; }

    public string? Area { get; set; }

    public string? ClinicName { get; set; }

    public string? Avatar { get; set; }

    public short? ExperienceYears { get; set; }

    public decimal? AvgRating { get; set; }

    public int ReviewCount { get; set; }

    public decimal? Price { get; set; }

    public DateTimeOffset? NextFreeSlot { get; set; }

    public string? Bio { get; set; }

    public string? ClinicAddress { get; set; }

    public List<string> Qualifications { get; set; } = new();
}

