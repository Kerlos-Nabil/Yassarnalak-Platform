using Yassarnalak.Domain.Enums;

namespace Yassarnalak.Domain.Entities;

public class Specialist : ApplicationUser
{
    public string Specialization { get; set; } = null!;
   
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

    public ICollection<Answer> Answers { get; set; } = new List<Answer>();

    public ICollection<Exercise> Exercises { get; set; } = new List<Exercise>();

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
