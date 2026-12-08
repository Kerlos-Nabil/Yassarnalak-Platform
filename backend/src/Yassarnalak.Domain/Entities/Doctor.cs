using Yassarnalak.Domain.Enums;

namespace Yassarnalak.Domain.Entities;

public class Doctor : ApplicationUser
{
    public string Specialty { get; set; } = null!;
    
    public string? ClinicName { get; set; }

    public string? ClinicAddress { get; set; }

    public short? ExperienceYears { get; set; }

    public string? Bio { get; set; }

    public VerificationStatus VerificationStatus { get; set; } = VerificationStatus.Pending;

    public decimal? AvgRating { get; set; }

    public ICollection<Child> Children { get; set; } = new List<Child>();

    public string? LicenseNo { get; set; }

    public string? Workplace { get; set; }

    public string? RejectionReason { get; set; }

    public string? ReviewedBy { get; set; }

    public DateTimeOffset? ReviewedAt { get; set; }

    public decimal Price { get; set; }

    public string? WorkDaysJson { get; set; }

    public string? SlotsJson { get; set; }

    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();

    public void Approve(string adminId)
    {
        VerificationStatus = VerificationStatus.Approved;
        RejectionReason = null;
        ReviewedBy = adminId;
        ReviewedAt = DateTimeOffset.UtcNow;
    }

    public void Reject(string adminId, string reason)
    {
        VerificationStatus = VerificationStatus.Rejected;
        RejectionReason = reason;
        ReviewedBy = adminId;
        ReviewedAt = DateTimeOffset.UtcNow;
    }
}
