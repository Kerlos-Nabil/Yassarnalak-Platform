namespace Yassarnalak.Application.DTOs;

public class ProfessionalDocumentDto
{
    public string Label { get; set; } = string.Empty;
    public string FileId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
}

public class ProfessionalSummaryDto
{
    public string Id { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string RoleOrType { get; set; } = string.Empty; // "doctor" | "specialist"
    public string Specialty { get; set; } = string.Empty;
    public string LicenseNo { get; set; } = string.Empty;
    public string Workplace { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? Governorate { get; set; }
    public string? Area { get; set; }
    public string? ClinicName { get; set; }
    public string? ClinicAddress { get; set; }
    public short? ExperienceYears { get; set; }
    public decimal? Price { get; set; }
    public string? Bio { get; set; }
    public string? RejectionReason { get; set; }
    public List<ProfessionalDocumentDto> Documents { get; set; } = [];
    public string Status { get; set; } = string.Empty;     // "pending" | "approved" | "rejected"
    public DateTimeOffset? CreatedAt { get; set; }
    public DateTimeOffset SubmittedAt { get; set; }
}