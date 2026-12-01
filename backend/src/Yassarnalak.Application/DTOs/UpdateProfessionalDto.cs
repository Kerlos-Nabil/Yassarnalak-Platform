
namespace Yassarnalak.Application.DTOs;

public class UpdateProfessionalDto
{
    public string? Bio { get; set; }

    public short? ExperienceYears { get; set; }

    public string? Specialty { get; set; }

    public string? ClinicName { get; set; }

    public string? ClinicAddress { get; set; }

    public decimal? Price { get; set; }

    public List<string>? Qualifications { get; set; }
}
