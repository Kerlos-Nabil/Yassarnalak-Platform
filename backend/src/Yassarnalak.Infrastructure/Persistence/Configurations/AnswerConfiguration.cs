using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Yassarnalak.Domain.Entities;

namespace Yassarnalak.Infrastructure.Persistence.Configurations;

public class AnswerConfiguration : IEntityTypeConfiguration<Answer>
{
    public void Configure(EntityTypeBuilder<Answer> builder)
    {
        builder.ToTable("answers");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.Id)
            .HasColumnName("id")
            .HasMaxLength(450);

        builder.Property(a => a.QuestionId)
            .HasColumnName("question_id")
            .HasMaxLength(450)
            .IsRequired();

        builder.Property(a => a.SpecialistId)
            .HasColumnName("specialist_id")
            .HasMaxLength(450)
            .IsRequired();

        builder.Property(a => a.Body)
            .HasColumnName("body")
            .HasMaxLength(3000)
            .IsRequired();

        builder.Property(a => a.CreatedAt)
            .HasColumnName("created_at")
            .HasColumnType("datetimeoffset")
            .IsRequired();

        builder.HasOne(a => a.Question)
            .WithOne(q => q.Answer)
            .HasForeignKey<Answer>(a => a.QuestionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(a => a.Specialist)
            .WithMany(s => s.Answers)
            .HasForeignKey(a => a.SpecialistId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasIndex(a => a.QuestionId).IsUnique();
        builder.HasIndex(a => new { a.SpecialistId, a.CreatedAt });
    }
}
