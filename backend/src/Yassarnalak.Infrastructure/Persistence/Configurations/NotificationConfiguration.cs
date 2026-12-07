using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Yassarnalak.Domain.Entities;

namespace Yassarnalak.Infrastructure.Persistence.Configurations;

public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> builder)
    {
        builder.ToTable("notification");

        builder.HasKey(n => n.Id);

        builder.Property(n => n.Id)
            .HasColumnName("id")
            .ValueGeneratedNever(); // the entity generates its own Guid

        builder.Property(n => n.UserId)
            .HasColumnName("user_id")
            .HasMaxLength(450) // same length Identity uses for user ids
            .IsRequired();

        builder.Property(n => n.Type)
            .HasColumnName("type")
            .HasConversion<string>() // store "ExerciseAssigned", not 0
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(n => n.Title)
            .HasColumnName("title")
            .HasMaxLength(Notification.MaxTitleLength)
            .IsRequired();

        builder.Property(n => n.Message)
            .HasColumnName("message")
            .HasMaxLength(Notification.MaxMessageLength)
            .IsRequired();

        builder.Property(n => n.TargetType)
            .HasColumnName("target_type")
            .HasMaxLength(Notification.MaxTargetTypeLength);

        builder.Property(n => n.TargetId)
            .HasColumnName("target_id")
            .HasMaxLength(Notification.MaxTargetIdLength);

        builder.Property(n => n.IsRead)
            .HasColumnName("is_read")
            .IsRequired();

        builder.Property(n => n.CreatedAt)
            .HasColumnName("created_at")
            .HasColumnType("datetimeoffset")
            .IsRequired();

        builder.Property(n => n.ReadAt)
            .HasColumnName("read_at")
            .HasColumnType("datetimeoffset");

        // Only a foreign key, no navigation property: we never load the user from a notification.
        // NoAction like every other relation in this project (avoids multiple cascade paths in SQL Server).
        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(n => n.UserId)
            .OnDelete(DeleteBehavior.NoAction);

        // Endpoint #73 always filters by user, and optionally by is_read, newest first.
        builder.HasIndex(n => new { n.UserId, n.IsRead, n.CreatedAt })
            .HasDatabaseName("ix_notification_user_read_created");
    }
}
