using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Yassarnalak.Domain.Entities;

namespace Yassarnalak.Infrastructure.Persistence.Configurations;

public class QuestionLikeConfiguration : IEntityTypeConfiguration<QuestionLike>
{
    public void Configure(EntityTypeBuilder<QuestionLike> builder)
    {
        builder.ToTable("question_likes");

        builder.HasKey(l => l.Id);

        builder.Property(l => l.Id)
            .HasColumnName("id")
            .HasMaxLength(450);

        builder.Property(l => l.QuestionId)
            .HasColumnName("question_id")
            .HasMaxLength(450)
            .IsRequired();

        builder.Property(l => l.ParentId)
            .HasColumnName("parent_id")
            .HasMaxLength(450)
            .IsRequired();

        builder.Property(l => l.CreatedAt)
            .HasColumnName("created_at")
            .HasColumnType("datetimeoffset")
            .IsRequired();

        builder.HasOne(l => l.Question)
            .WithMany(q => q.Likes)
            .HasForeignKey(l => l.QuestionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(l => l.Parent)
            .WithMany(p => p.QuestionLikes)
            .HasForeignKey(l => l.ParentId)
            .OnDelete(DeleteBehavior.NoAction);

        // Enforce unique Like per Parent per Question at the database level
        builder.HasIndex(l => new { l.QuestionId, l.ParentId }).IsUnique();
    }
}
