namespace Yassarnalak.Application.DTOs;

public class CreateSpecialistDto
{
    public string FullName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string? PhoneNumber { get; set; }

    public string? Governorate { get; set; }

    public string? Area { get; set; }

    public string Specialization { get; set; } = null!;

    public short? ExperienceYears { get; set; }

    public string? Bio { get; set; }
}
