using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Yassarnalak.Domain.Entities;

namespace Yassarnalak.Infrastructure.Persistence.Configurations;

public class ChildConfiguration : IEntityTypeConfiguration<Child>
{
    public void Configure(EntityTypeBuilder<Child> builder)
    {
        builder.ToTable("child", t =>
        {
            t.HasCheckConstraint("CK_Child_Points_NonNegative", "[points] >= 0");
            t.HasCheckConstraint("CK_Child_CurrentStreak_NonNegative", "[current_streak] >= 0");
            t.HasCheckConstraint("CK_Child_LongestStreak_NonNegative", "[longest_streak] >= 0");
        });

        builder.Property(c => c.ParentId)
            .HasColumnName("parent_id")
            .HasMaxLength(450)
            .IsRequired();

        builder.Property(c => c.DoctorId)
            .HasColumnName("doctor_id")
            .HasMaxLength(450);

        builder.Property(c => c.SpecialistId)
            .HasColumnName("specialist_id")
            .HasMaxLength(450);

        builder.Property(c => c.Nickname)
            .HasColumnName("nickname")
            .HasMaxLength(50);

        builder.Property(c => c.BirthDate)
            .HasColumnName("birth_date")
            .HasColumnType("date")
            .IsRequired();

        builder.Property(c => c.Gender)
            .HasColumnName("gender")
            .HasMaxLength(10)
            .IsRequired();

        builder.Property(c => c.Avatar)
            .HasColumnName("avatar")
            .HasMaxLength(255);

        builder.Property(c => c.LearningDifficulty)
            .HasColumnName("learning_difficulty")
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(c => c.BirthCertificateUrl)
            .HasColumnName("birth_certificate_url")
            .HasMaxLength(500);

        builder.Property(c => c.Points)
            .HasColumnName("points")
            .HasDefaultValue(0);

        builder.Property(c => c.CurrentStreak)
            .HasColumnName("current_streak")
            .HasDefaultValue(0);

        builder.Property(c => c.LongestStreak)
            .HasColumnName("longest_streak")
            .HasDefaultValue(0);

        builder.Property(c => c.LastActivityDate)
            .HasColumnName("last_activity_date")
            .HasColumnType("date");

        builder.HasIndex(c => new { c.Points, c.CurrentStreak, c.LongestStreak })
            .HasDatabaseName("IX_child_leaderboard");

        builder.HasOne(c => c.Parent)
            .WithMany(p => p.Children)
            .HasForeignKey(c => c.ParentId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(c => c.Doctor)
            .WithMany(d => d.Children)
            .HasForeignKey(c => c.DoctorId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(c => c.Specialist)
            .WithMany(s => s.Children)
            .HasForeignKey(c => c.SpecialistId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
