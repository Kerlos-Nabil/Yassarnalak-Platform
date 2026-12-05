using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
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
   
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);


}

