
namespace Yassarnalak.Domain.Entities;

public abstract class Professional : ApplicationUser
{
    public string Specialty { get; set; } = null!;

    public short? ExperienceYears { get; set; }

    public string? Bio { get; set; }

    public string VerificationStatus { get; set; } = "pending";

    public string? RejectionReason { get; set; }

    public string? ReviewedBy { get; set; }

    public DateTimeOffset? ReviewedAt { get; set; }

    public decimal? AvgRating { get; set; }
    public int ReviewCount { get; set; } = 0;
     

    public string? LicenseNo { get; set; }

    public string? Workplace { get; set; }
    public ICollection<Qualification> Qualifications { get; set; } = new List<Qualification>();

    public ICollection<ProfessionalAvailability> Availabilities { get; set; }
    = new List<ProfessionalAvailability>();

    public ICollection<ChildProfessionalLink> ChildLinks { get; set; }
    = new List<ChildProfessionalLink>();
}
