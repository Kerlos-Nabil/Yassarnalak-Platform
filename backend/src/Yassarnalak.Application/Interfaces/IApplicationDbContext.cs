using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Yassarnalak.Domain.Entities;

namespace Yassarnalak.Application.Interfaces;

public interface IApplicationDbContext
{
    DbSet<ApplicationUser> Users { get; }

    DbSet<Parent> Parents { get; }

    DbSet<Doctor> Doctors { get; }

    DbSet<Specialist> Specialists { get; }

    DbSet<Child> Children { get; }

    DbSet<IdentityUserRole<string>> UserRoles { get; }
    DbSet<IdentityRole> Roles { get; }

    DbSet<AuditLogEntry> AuditLogEntries { get; }
   
    DbSet<ExerciseTemplate> ExerciseTemplates { get; }

    DbSet<Exercise> Exercises { get; }

    DbSet<Assignment> Assignments { get; }

    DbSet<Question> Questions { get; }

    DbSet<Answer> Answers { get; }

    DbSet<QuestionLike> QuestionLikes { get; }

    DbSet<Booking> Bookings { get; }

    DbSet<Notification> Notifications { get; }

    DatabaseFacade Database { get; }

    ChangeTracker ChangeTracker { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);


}

