using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Yassarnalak.Domain.Entities;

namespace Yassarnalak.Infrastructure.Persistence.Configurations;

public class ExerciseConfiguration : IEntityTypeConfiguration<Exercise>
{
    public void Configure(EntityTypeBuilder<Exercise> builder)
    {
        builder.ToTable("exercise");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id)
            .HasColumnName("id")
            .ValueGeneratedNever(); // the entity generates its own Guid

        builder.Property(e => e.SpecialistId)
            .HasColumnName("specialist_id")
            .HasMaxLength(450) // same length Identity uses for user ids
            .IsRequired();

        builder.Property(e => e.TemplateId)
            .HasColumnName("template_id")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(e => e.Title)
            .HasColumnName("title")
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(e => e.LearningDifficulty)
            .HasColumnName("learning_difficulty")
            .HasConversion<string>() // store "Dyslexia" as text, not 1
            .HasMaxLength(20);

        builder.Property(e => e.SkillArea)
            .HasColumnName("skill_area")
            .HasMaxLength(50);

        builder.Property(e => e.Level)
            .HasColumnName("level")
            .HasConversion<string>()
            .HasMaxLength(10);

        builder.Property(e => e.AudioText)
            .HasColumnName("audio_text")
            .HasMaxLength(200);

        // Reference returned by the file storage service. No foreign key yet:
        // the file table belongs to Member 5 and does not exist. Add the FK when it does.
        builder.Property(e => e.AudioFileId)
            .HasColumnName("audio_file_id")
            .HasMaxLength(100);

        builder.Property(e => e.PrivateNote)
            .HasColumnName("private_note")
            .HasMaxLength(1000);

        builder.Property(e => e.Status)
            .HasColumnName("status")
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(e => e.CreatedAt)
            .HasColumnName("created_at")
            .HasColumnType("datetimeoffset")
            .IsRequired();

        builder.Property(e => e.UpdatedAt)
            .HasColumnName("updated_at")
            .HasColumnType("datetimeoffset")
            .IsRequired();

        // Questions and their options are stored as one JSON column.
        builder.OwnsMany(e => e.Questions, questions =>
        {
            questions.ToJson("questions");
            questions.OwnsMany(q => q.Options);
        });

        builder.HasOne(e => e.Specialist)
            .WithMany(s => s.Exercises)
            .HasForeignKey(e => e.SpecialistId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(e => e.Template)
            .WithMany()
            .HasForeignKey(e => e.TemplateId)
            .OnDelete(DeleteBehavior.NoAction);

        // Endpoint #39 filters by owner and usually by status.
        builder.HasIndex(e => new { e.SpecialistId, e.Status })
            .HasDatabaseName("ix_exercise_specialist_status");

        // Endpoint #86 (files, Member 5) finds the exercise that owns an audio file
        // to decide who may download it.
        builder.HasIndex(e => e.AudioFileId)
            .IsUnique()
            .HasFilter("[audio_file_id] IS NOT NULL")
            .HasDatabaseName("ix_exercise_audio_file_id");
    }
}
