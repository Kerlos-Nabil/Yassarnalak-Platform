using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Yassarnalak.Domain.Entities;

namespace Yassarnalak.Infrastructure.Persistence.Configurations;

public class AuditLogEntryConfiguration : IEntityTypeConfiguration<AuditLogEntry>
{
    public void Configure(EntityTypeBuilder<AuditLogEntry> builder)
    {
        builder.ToTable("AuditLogEntries");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.Id)
            .HasMaxLength(450);

        builder.Property(a => a.AdminId)
            .HasMaxLength(450)
            .IsRequired();

        builder.Property(a => a.Action)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(a => a.TargetType)
            .HasMaxLength(100);

        builder.Property(a => a.TargetId)
            .HasMaxLength(450);

        builder.Property(a => a.Details)
            .HasMaxLength(2000);

        builder.Property(a => a.CreatedAt)
            .HasColumnType("datetimeoffset")
            .IsRequired();

        builder.HasIndex(a => a.AdminId);
        builder.HasIndex(a => a.CreatedAt);
        builder.HasIndex(a => new { a.TargetType, a.TargetId });
    }
}
