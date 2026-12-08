using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Yassarnalak.Domain.Entities;
using Yassarnalak.Domain.Enums;

namespace Yassarnalak.Infrastructure.Persistence.Configurations;

public class SpecialistConfiguration : IEntityTypeConfiguration<Specialist>
{
    public void Configure(EntityTypeBuilder<Specialist> builder)
    {
        builder.ToTable("specialist", t =>
        {
            t.HasCheckConstraint("CK_specialist_avg_rating_range", "[avg_rating] IS NULL OR ([avg_rating] >= 0 AND [avg_rating] <= 5)");
        });

        builder.Property(s => s.Specialization)
            .HasColumnName("specialization")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(s => s.LicenseNo)
            .HasColumnName("license_no")
            .HasMaxLength(100);

        builder.Property(s => s.Workplace)
            .HasColumnName("workplace")
            .HasMaxLength(150);

        builder.Property(s => s.ExperienceYears)
            .HasColumnName("experience_years");

        builder.Property(s => s.Bio)
            .HasColumnName("bio")
            .HasColumnType("nvarchar(max)");

        builder.Property(s => s.VerificationStatus)
            .HasColumnName("verification_status")
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired()
            .HasDefaultValue(VerificationStatus.Pending);

        builder.Property(s => s.RejectionReason)
            .HasColumnName("rejection_reason")
            .HasMaxLength(500);

        builder.Property(s => s.ReviewedBy)
            .HasColumnName("reviewed_by")
            .HasMaxLength(450);

        builder.Property(s => s.ReviewedAt)
            .HasColumnName("reviewed_at");

        builder.Property(s => s.AvgRating)
            .HasColumnName("avg_rating")
            .HasPrecision(3, 2);

        builder.HasIndex(s => s.VerificationStatus)
            .HasDatabaseName("ix_specialist_verification_status");

        builder.HasIndex(s => s.ReviewedBy)
            .HasDatabaseName("ix_specialist_reviewed_by");

        builder.HasMany(s => s.Children)
            .WithOne(c => c.Specialist)
            .HasForeignKey(c => c.SpecialistId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}