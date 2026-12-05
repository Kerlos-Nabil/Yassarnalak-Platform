using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Yassarnalak.Domain.Entities;
using Yassarnalak.Domain.Enums;

namespace Yassarnalak.Infrastructure.Persistence.Configurations;

public class QuestionConfiguration : IEntityTypeConfiguration<Question>
{
    public void Configure(EntityTypeBuilder<Question> builder)
    {
        builder.ToTable("questions");

        builder.HasKey(q => q.Id);

        builder.Property(q => q.Id)
            .HasColumnName("id")
            .HasMaxLength(450);

        builder.Property(q => q.ParentId)
            .HasColumnName("parent_id")
            .HasMaxLength(450)
            .IsRequired();

        builder.Property(q => q.Category)
            .HasColumnName("category")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(q => q.Title)
            .HasColumnName("title")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(q => q.Body)
            .HasColumnName("body")
            .HasMaxLength(2000)
            .IsRequired();

        builder.Property(q => q.Status)
            .HasColumnName("status")
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired()
            .HasDefaultValue(QuestionStatus.Pending);

        builder.Property(q => q.CreatedAt)
            .HasColumnName("created_at")
            .HasColumnType("datetimeoffset")
            .IsRequired();

        builder.Property(q => q.UpdatedAt)
            .HasColumnName("updated_at")
            .HasColumnType("datetimeoffset");

        builder.Property(q => q.PublishedAt)
            .HasColumnName("published_at")
            .HasColumnType("datetimeoffset");

        builder.HasOne(q => q.Parent)
            .WithMany(p => p.Questions)
            .HasForeignKey(q => q.ParentId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasIndex(q => new { q.Status, q.Category, q.PublishedAt });
        builder.HasIndex(q => new { q.ParentId, q.CreatedAt });
    }
}
