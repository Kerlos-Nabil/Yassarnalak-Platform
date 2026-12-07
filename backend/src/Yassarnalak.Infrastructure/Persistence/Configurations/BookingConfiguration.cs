using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Yassarnalak.Domain.Entities;
using Yassarnalak.Domain.Enums;

namespace Yassarnalak.Infrastructure.Persistence.Configurations;

public class BookingConfiguration : IEntityTypeConfiguration<Booking>
{
    public void Configure(EntityTypeBuilder<Booking> builder)
    {
        builder.ToTable("bookings");

        builder.HasKey(b => b.Id);

        builder.Property(b => b.Id)
            .HasColumnName("id")
            .HasMaxLength(450);

        builder.Property(b => b.ParentId)
            .HasColumnName("parent_id")
            .HasMaxLength(450)
            .IsRequired();

        builder.Property(b => b.ChildId)
            .HasColumnName("child_id")
            .HasMaxLength(450)
            .IsRequired();

        builder.Property(b => b.DoctorId)
            .HasColumnName("doctor_id")
            .HasMaxLength(450)
            .IsRequired();

        builder.Property(b => b.Date)
            .HasColumnName("date")
            .HasColumnType("date")
            .IsRequired();

        builder.Property(b => b.Slot)
            .HasColumnName("slot")
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(b => b.Status)
            .HasColumnName("status")
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired()
            .HasDefaultValue(BookingStatus.Confirmed);

        builder.Property(b => b.Notes)
            .HasColumnName("notes")
            .HasMaxLength(500);

        builder.Property(b => b.CreatedAt)
            .HasColumnName("created_at")
            .HasColumnType("datetimeoffset")
            .IsRequired();

        builder.Property(b => b.UpdatedAt)
            .HasColumnName("updated_at")
            .HasColumnType("datetimeoffset");

        builder.Property(b => b.CancelledAt)
            .HasColumnName("cancelled_at")
            .HasColumnType("datetimeoffset");

        builder.HasOne(b => b.Parent)
            .WithMany(p => p.Bookings)
            .HasForeignKey(b => b.ParentId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(b => b.Child)
            .WithMany(c => c.Bookings)
            .HasForeignKey(b => b.ChildId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(b => b.Doctor)
            .WithMany(d => d.Bookings)
            .HasForeignKey(b => b.DoctorId)
            .OnDelete(DeleteBehavior.NoAction);

        // Prevent double-booking the same doctor slot for active (non-cancelled) bookings
        builder.HasIndex(b => new { b.DoctorId, b.Date, b.Slot })
            .IsUnique()
            .HasFilter("[status] <> N'Cancelled'")
            .HasDatabaseName("IX_bookings_doctor_date_slot_active");

        // Prevent duplicate confirmed booking for the same child and doctor
        builder.HasIndex(b => new { b.ParentId, b.ChildId, b.DoctorId })
            .IsUnique()
            .HasFilter("[status] = N'Confirmed'")
            .HasDatabaseName("IX_bookings_parent_child_doctor_confirmed");

        builder.HasIndex(b => new { b.DoctorId, b.Status, b.Date });
        builder.HasIndex(b => new { b.ParentId, b.Status, b.Date });
    }
}
