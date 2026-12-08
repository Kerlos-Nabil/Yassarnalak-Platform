using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Yassarnalak.Domain.Entities;
using Yassarnalak.Domain.Enums;

namespace Yassarnalak.Infrastructure.Persistence.Configurations;

public class DoctorConfiguration : IEntityTypeConfiguration<Doctor>
{
    public void Configure(EntityTypeBuilder<Doctor> builder)
    {
        builder.ToTable("doctor", t =>
        {
            t.HasCheckConstraint("CK_doctor_price_non_negative", "[price] >= 0");
            t.HasCheckConstraint("CK_doctor_avg_rating_range", "[avg_rating] IS NULL OR ([avg_rating] >= 0 AND [avg_rating] <= 5)");
        });

        builder.Property(d => d.Specialty)
            .HasColumnName("specialty")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(d => d.LicenseNo)
            .HasColumnName("license_no")
            .HasMaxLength(100);

        builder.Property(d => d.Workplace)
            .HasColumnName("workplace")
            .HasMaxLength(150);

        builder.Property(d => d.ClinicName)
            .HasColumnName("clinic_name")
            .HasMaxLength(150);

        builder.Property(d => d.ClinicAddress)
            .HasColumnName("clinic_address")
            .HasMaxLength(255);

        builder.Property(d => d.ExperienceYears)
            .HasColumnName("experience_years");

        builder.Property(d => d.Bio)
            .HasColumnName("bio")
            .HasColumnType("nvarchar(max)");

        builder.Property(d => d.VerificationStatus)
            .HasColumnName("verification_status")
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired()
            .HasDefaultValue(VerificationStatus.Pending);

        builder.Property(d => d.RejectionReason)
            .HasColumnName("rejection_reason")
            .HasMaxLength(500);

        builder.Property(d => d.ReviewedBy)
            .HasColumnName("reviewed_by")
            .HasMaxLength(450);

        builder.Property(d => d.ReviewedAt)
            .HasColumnName("reviewed_at");

        builder.Property(d => d.AvgRating)
            .HasColumnName("avg_rating")
            .HasPrecision(3, 2);

        builder.Property(d => d.Price)
            .HasColumnName("price")
            .HasPrecision(18, 2);

        builder.Property(d => d.WorkDaysJson)
            .HasColumnName("work_days_json");

        builder.Property(d => d.SlotsJson)
            .HasColumnName("slots_json");

        builder.HasIndex(d => d.VerificationStatus)
            .HasDatabaseName("ix_doctor_verification_status");

        builder.HasIndex(d => d.ReviewedBy)
            .HasDatabaseName("ix_doctor_reviewed_by");

        builder.HasMany(d => d.Children)
            .WithOne(c => c.Doctor)
            .HasForeignKey(c => c.DoctorId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}