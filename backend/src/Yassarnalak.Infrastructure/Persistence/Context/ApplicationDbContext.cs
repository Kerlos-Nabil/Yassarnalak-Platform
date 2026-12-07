using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Yassarnalak.Application.Interfaces;
using Yassarnalak.Domain.Entities;

namespace Yassarnalak.Infrastructure.Persistence.Context;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>, IApplicationDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Child> Children { get; set; } = null!;

    public DbSet<Doctor> Doctors { get; set; } = null!;

    public DbSet<Specialist> Specialists { get; set; } = null!;

    public DbSet<Parent> Parents { get; set; } = null!;

    public DbSet<ExerciseTemplate> ExerciseTemplates { get; set; } = null!;

    public DbSet<Exercise> Exercises { get; set; } = null!;

    public DbSet<Assignment> Assignments { get; set; } = null!;

    public DbSet<Question> Questions { get; set; } = null!;

    public DbSet<Answer> Answers { get; set; } = null!;

    public DbSet<QuestionLike> QuestionLikes { get; set; } = null!;

    public DbSet<Booking> Bookings { get; set; } = null!;

    public DbSet<Notification> Notifications { get; set; } = null!;

    public DbSet<AuditLogEntry> AuditLogEntries { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Apply entity configurations from current assembly (Configurations folder)
        builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return base.SaveChangesAsync(cancellationToken);
    }
}
