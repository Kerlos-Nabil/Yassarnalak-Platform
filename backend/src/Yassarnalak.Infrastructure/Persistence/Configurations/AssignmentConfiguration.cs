using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Yassarnalak.Domain.Entities;

namespace Yassarnalak.Infrastructure.Persistence.Configurations;

public class AssignmentConfiguration : IEntityTypeConfiguration<Assignment>
{
    public void Configure(EntityTypeBuilder<Assignment> builder)
    {
        builder.ToTable("assignment");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        builder.Property(a => a.ExerciseId)
            .HasColumnName("exercise_id")
            .IsRequired();

        builder.Property(a => a.ChildId)
            .HasColumnName("child_id")
            .HasMaxLength(450)
            .IsRequired();

        builder.Property(a => a.AssignedBy)
            .HasColumnName("assigned_by")
            .HasMaxLength(450)
            .IsRequired();

        builder.Property(a => a.AssignedAt)
            .HasColumnName("assigned_at")
            .HasColumnType("datetimeoffset")
            .IsRequired();

        builder.Property(a => a.Status)
            .HasColumnName("status")
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(a => a.CompletedAt)
            .HasColumnName("completed_at")
            .HasColumnType("datetimeoffset");

        builder.HasOne(a => a.Exercise)
            .WithMany()
            .HasForeignKey(a => a.ExerciseId)
            .OnDelete(DeleteBehavior.NoAction);

        // No navigation property on Assignment for these two: we only need the foreign keys.
        builder.HasOne<Child>()
            .WithMany()
            .HasForeignKey(a => a.ChildId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne<Specialist>()
            .WithMany()
            .HasForeignKey(a => a.AssignedBy)
            .OnDelete(DeleteBehavior.NoAction);

        // Endpoint #48 (and Member 4's "my assignments") filter by child and status.
        builder.HasIndex(a => new { a.ChildId, a.Status })
            .HasDatabaseName("ix_assignment_child_status");

        builder.HasIndex(a => a.ExerciseId)
            .HasDatabaseName("ix_assignment_exercise");
    }
}
