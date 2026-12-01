
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Yassarnalak.Domain.Entities;

namespace Yassarnalak.Infrastructure.Persistence.Configurations;

public class ChildProfessionalLinkConfiguration
    : IEntityTypeConfiguration<ChildProfessionalLink>
{
    public void Configure(EntityTypeBuilder<ChildProfessionalLink> builder)
    {
        builder.HasKey(link => link.Id);

        builder.Property(link => link.Status)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(link => link.CreatedAt)
            .IsRequired();

        builder.HasOne(link => link.Child)
            .WithMany(child => child.ProfessionalLinks)
            .HasForeignKey(link => link.ChildId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(link => link.Professional)
            .WithMany(professional => professional.ChildLinks)
            .HasForeignKey(link => link.ProfessionalId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(link => new
        {
            link.ChildId,
            link.ProfessionalId,
            link.Status
        });
    }
}
