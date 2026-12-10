using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Yassarnalak.Application.Common.Models;
using Yassarnalak.Application.DTOs;
using Yassarnalak.Application.Interfaces;
using Yassarnalak.Domain.Entities;
using Yassarnalak.Domain.Enums;
using Yassarnalak.Infrastructure.Persistence.Context;

namespace Yassarnalak.Infrastructure.Repositories;

public class AdminRepository : IAdminRepository
{
    private readonly ApplicationDbContext _context;

    public AdminRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<ProfessionalSummaryDto>> GetProfessionalsPageAsync(
        VerificationStatus? status,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var doctorsQuery = _context.Doctors.AsNoTracking();
        var specialistsQuery = _context.Specialists.AsNoTracking();

        if (status.HasValue)
        {
            doctorsQuery = doctorsQuery.Where(d => d.VerificationStatus == status.Value);
            specialistsQuery = specialistsQuery.Where(s => s.VerificationStatus == status.Value);
        }

        var combinedQuery = doctorsQuery
            .Select(d => new
            {
                d.Id,
                d.FullName,
                Email = d.Email ?? string.Empty,
                RoleOrType = "doctor",
                Specialty = d.Specialty,
                LicenseNo = d.LicenseNo ?? string.Empty,
                Workplace = d.ClinicName ?? d.Workplace ?? string.Empty,
                d.PhoneNumber,
                d.Governorate,
                d.Area,
                d.ClinicName,
                d.ClinicAddress,
                d.ExperienceYears,
                Price = (decimal?)d.Price,
                d.Bio,
                d.RejectionReason,
                d.VerificationStatus,
                d.CreatedAt
            })
            .Concat(specialistsQuery.Select(s => new
            {
                s.Id,
                s.FullName,
                Email = s.Email ?? string.Empty,
                RoleOrType = "specialist",
                Specialty = s.Specialization,
                LicenseNo = s.LicenseNo ?? string.Empty,
                Workplace = s.Workplace ?? string.Empty,
                s.PhoneNumber,
                s.Governorate,
                s.Area,
                ClinicName = (string?)null,
                ClinicAddress = (string?)null,
                s.ExperienceYears,
                Price = (decimal?)null,
                s.Bio,
                s.RejectionReason,
                s.VerificationStatus,
                s.CreatedAt
            }));

        var totalCount = await combinedQuery.CountAsync(cancellationToken);

        var rows = await combinedQuery
            .OrderByDescending(x => x.CreatedAt)
            .ThenBy(x => x.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var items = rows
            .Select(x => new ProfessionalSummaryDto
            {
                Id = x.Id,
                FullName = x.FullName,
                Email = x.Email,
                RoleOrType = x.RoleOrType,
                Specialty = x.Specialty,
                LicenseNo = x.LicenseNo,
                Workplace = x.Workplace,
                PhoneNumber = x.PhoneNumber,
                Governorate = x.Governorate,
                Area = x.Area,
                ClinicName = x.ClinicName,
                ClinicAddress = x.ClinicAddress,
                ExperienceYears = x.ExperienceYears,
                Price = x.Price,
                Bio = x.Bio,
                RejectionReason = x.RejectionReason,
                Documents = new List<ProfessionalDocumentDto>(),
                Status = x.VerificationStatus.ToString().ToLowerInvariant(),
                CreatedAt = x.CreatedAt,
                SubmittedAt = x.CreatedAt
            })
            .ToList();

        return PagedResult<ProfessionalSummaryDto>.Create(items, page, pageSize, totalCount);
    }

    public Task<Doctor?> GetDoctorByIdAsync(string professionalId, CancellationToken cancellationToken = default) =>
        _context.Doctors.FirstOrDefaultAsync(d => d.Id == professionalId, cancellationToken);

    public Task<Specialist?> GetSpecialistByIdAsync(string professionalId, CancellationToken cancellationToken = default) =>
        _context.Specialists.FirstOrDefaultAsync(s => s.Id == professionalId, cancellationToken);

    public async Task<PagedResult<AdminUserDto>> GetUsersPageAsync(
        string? role,
        bool? isActive,
        UserStatus? status,
        string? search,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Users.AsNoTracking().AsQueryable();

        if (isActive.HasValue)
        {
            query = query.Where(u => u.IsActive == isActive.Value);
        }

        if (status.HasValue)
        {
            query = query.Where(u => u.Status == status.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLowerInvariant();
            query = query.Where(u =>
                u.FullName.ToLower().Contains(term) ||
                (u.Email != null && u.Email.ToLower().Contains(term)) ||
                (u.UserName != null && u.UserName.ToLower().Contains(term)));
        }

        if (!string.IsNullOrWhiteSpace(role))
        {
            var normalizedRole = role.Trim().ToLowerInvariant();
            var roleUserIdsQuery =
                from ur in _context.UserRoles.AsNoTracking()
                join r in _context.Roles.AsNoTracking() on ur.RoleId equals r.Id
                where r.Name != null && r.Name.ToLower() == normalizedRole
                select ur.UserId;

            query = query.Where(u => roleUserIdsQuery.Contains(u.Id));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var users = await query
            .OrderByDescending(u => u.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var userIds = users.Select(u => u.Id).ToList();

        var rolesLookup = await (
            from ur in _context.UserRoles.AsNoTracking()
            join r in _context.Roles.AsNoTracking() on ur.RoleId equals r.Id
            where userIds.Contains(ur.UserId)
            select new { ur.UserId, RoleName = r.Name ?? string.Empty }
        ).ToListAsync(cancellationToken);

        var roleByUserId = rolesLookup
            .GroupBy(x => x.UserId)
            .ToDictionary(g => g.Key, g => g.First().RoleName.ToLowerInvariant());

        var items = users.Select(user => new AdminUserDto
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            Role = roleByUserId.GetValueOrDefault(user.Id, string.Empty),
            Status = user.Status.ToString().ToLowerInvariant(),
            IsActive = user.IsActive.ToString().ToLowerInvariant(),
            CreatedAt = user.CreatedAt
        }).ToList();

        return PagedResult<AdminUserDto>.Create(items, page, pageSize, totalCount);
    }

    public Task<ApplicationUser?> GetUserByIdAsync(string userId, CancellationToken cancellationToken = default) =>
        _context.Users.FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

    public async Task<PagedResult<AuditLogDto>> GetAuditLogsPageAsync(
        string? adminId,
        string? action,
        DateTimeOffset? from,
        DateTimeOffset? to,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var logsQuery = _context.AuditLogEntries.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(adminId))
        {
            var cleanAdminId = adminId.Trim();
            logsQuery = logsQuery.Where(x => x.AdminId == cleanAdminId);
        }

        if (!string.IsNullOrWhiteSpace(action))
        {
            var cleanAction = action.Trim().ToLowerInvariant();
            logsQuery = logsQuery.Where(x => x.Action.ToLower().Contains(cleanAction));
        }

        if (from.HasValue)
        {
            logsQuery = logsQuery.Where(x => x.CreatedAt >= from.Value);
        }

        if (to.HasValue)
        {
            logsQuery = logsQuery.Where(x => x.CreatedAt <= to.Value);
        }

        var totalCount = await logsQuery.CountAsync(cancellationToken);

        var rawLogs = await logsQuery
            .OrderByDescending(x => x.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var adminIds = rawLogs
            .Select(x => x.AdminId)
            .Where(id => !string.IsNullOrWhiteSpace(id))
            .Distinct()
            .ToList();

        var adminNamesMap = await _context.Users
            .AsNoTracking()
            .Where(u => adminIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => u.FullName, cancellationToken);

        var items = rawLogs.Select(log => new AuditLogDto
        {
            Id = log.Id,
            AdminId = log.AdminId,
            AdminName = adminNamesMap.GetValueOrDefault(log.AdminId, "Admin"),
            Action = log.Action,
            TargetType = log.TargetType ?? string.Empty,
            TargetId = log.TargetId ?? string.Empty,
            Details = log.Details,
            CreatedAt = log.CreatedAt
        }).ToList();

        return PagedResult<AuditLogDto>.Create(items, page, pageSize, totalCount);
    }

    public async Task<AdminAnalyticsOverviewDto> GetAnalyticsOverviewAsync(CancellationToken cancellationToken = default)
    {
        var usersByRole = await (
            from ur in _context.UserRoles.AsNoTracking()
            join r in _context.Roles.AsNoTracking() on ur.RoleId equals r.Id
            group ur by (r.Name ?? "Unknown") into g
            select new { RoleName = g.Key, Count = g.Count() }
        ).ToDictionaryAsync(x => x.RoleName, x => x.Count, cancellationToken);

        var approvedDoctors = await _context.Doctors
            .AsNoTracking()
            .CountAsync(d => d.VerificationStatus == VerificationStatus.Approved, cancellationToken);

        var pendingDoctors = await _context.Doctors
            .AsNoTracking()
            .CountAsync(d => d.VerificationStatus == VerificationStatus.Pending, cancellationToken);

        var approvedSpecialists = await _context.Specialists
            .AsNoTracking()
            .CountAsync(s => s.VerificationStatus == VerificationStatus.Approved, cancellationToken);

        var pendingSpecialists = await _context.Specialists
            .AsNoTracking()
            .CountAsync(s => s.VerificationStatus == VerificationStatus.Pending, cancellationToken);

        var totalChildren = await _context.Children
            .AsNoTracking()
            .CountAsync(cancellationToken);

        var exercisesByStatus = await _context.Exercises
            .AsNoTracking()
            .GroupBy(e => e.Status.ToString())
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Status, x => x.Count, cancellationToken);

        var assignmentsTotal = await _context.Assignments
            .AsNoTracking()
            .CountAsync(cancellationToken);

        var assignmentsCompleted = await _context.Assignments
            .AsNoTracking()
            .CountAsync(a => a.Status == AssignmentStatus.Completed, cancellationToken);

        var completionRate = assignmentsTotal == 0
            ? 0
            : Math.Round(assignmentsCompleted * 100.0 / assignmentsTotal, 2);

        return new AdminAnalyticsOverviewDto
        {
            UsersByRole = usersByRole,
            VerifiedProfessionals = approvedDoctors + approvedSpecialists,
            PendingProfessionals = pendingDoctors + pendingSpecialists,
            TotalChildren = totalChildren,
            ExercisesByStatus = exercisesByStatus,
            AssignmentsTotal = assignmentsTotal,
            AssignmentsCompleted = assignmentsCompleted,
            CompletionRate = completionRate
        };
    }

    public async Task<List<TimeseriesPointDto>> GetRegistrationTimeseriesAsync(
        DateTimeOffset startDate,
        DateTimeOffset endDate,
        CancellationToken cancellationToken = default)
    {
        var grouped = await _context.Users
            .AsNoTracking()
            .Where(u => u.CreatedAt >= startDate && u.CreatedAt <= endDate)
            .GroupBy(u => u.CreatedAt.Date)
            .Select(g => new
            {
                Day = g.Key,
                Value = (double)g.Count()
            })
            .OrderBy(x => x.Day)
            .ToListAsync(cancellationToken);

        return grouped.Select(x => new TimeseriesPointDto
        {
            Date = x.Day.ToString("yyyy-MM-dd"),
            Value = x.Value
        }).ToList();
    }

    public async Task<string?> UpdateUserRoleAsync(
        string targetUserId,
        string normalizedRole,
        CancellationToken cancellationToken = default)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == targetUserId, cancellationToken)
            ?? throw new KeyNotFoundException($"User with id '{targetUserId}' was not found.");

        var roleEntity = await _context.Roles
            .FirstOrDefaultAsync(r => r.Name != null && r.Name.ToLower() == normalizedRole.ToLower(), cancellationToken)
            ?? throw new ArgumentException($"Role '{normalizedRole}' does not exist.", nameof(normalizedRole));

        var existingUserRoles = await _context.UserRoles
            .Where(ur => ur.UserId == user.Id)
            .ToListAsync(cancellationToken);

        if (existingUserRoles.Count == 1 && existingUserRoles[0].RoleId == roleEntity.Id)
        {
            return null;
        }

        var oldRoleIds = existingUserRoles.Select(ur => ur.RoleId).ToList();
        var oldRoleNames = await _context.Roles
            .AsNoTracking()
            .Where(r => oldRoleIds.Contains(r.Id) && r.Name != null)
            .Select(r => r.Name!)
            .ToListAsync(cancellationToken);

        var resolvedNewRoleName = roleEntity.Name ?? normalizedRole;
        if (string.Equals(resolvedNewRoleName, "child", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Users cannot be converted to the Child role.");
        }

        await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

        foreach (var oldRoleName in oldRoleNames)
        {
            await HandleOldRoleCleanupAsync(user.Id, oldRoleName, resolvedNewRoleName, cancellationToken);
        }

        if (existingUserRoles.Count > 0)
        {
            _context.UserRoles.RemoveRange(existingUserRoles);
        }

        _context.UserRoles.Add(new IdentityUserRole<string>
        {
            UserId = user.Id,
            RoleId = roleEntity.Id
        });

        await _context.SaveChangesAsync(cancellationToken);

        await EnsureNewRoleProfileAsync(user.Id, resolvedNewRoleName, cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        return resolvedNewRoleName;
    }

    private async Task EnsureNewRoleProfileAsync(
        string userId,
        string newRoleName,
        CancellationToken cancellationToken)
    {
        switch (newRoleName.ToLowerInvariant())
        {
            case "doctor":
                await _context.Database.ExecuteSqlRawAsync(
                    """
                    IF NOT EXISTS (SELECT 1 FROM dbo.doctor WHERE Id = {0})
                    BEGIN
                        INSERT INTO dbo.doctor (Id, specialty, verification_status, price)
                        VALUES ({0}, N'', N'Pending', 0.0);
                    END
                    """,
                    new object[] { userId },
                    cancellationToken);
                break;

            case "specialist":
                await _context.Database.ExecuteSqlRawAsync(
                    """
                    IF NOT EXISTS (SELECT 1 FROM dbo.specialist WHERE Id = {0})
                    BEGIN
                        INSERT INTO dbo.specialist (Id, specialization, verification_status)
                        VALUES ({0}, N'', N'Pending');
                    END
                    """,
                    new object[] { userId },
                    cancellationToken);
                break;

            case "parent":
                await _context.Database.ExecuteSqlRawAsync(
                    """
                    IF NOT EXISTS (SELECT 1 FROM dbo.parent WHERE Id = {0})
                    BEGIN
                        INSERT INTO dbo.parent (Id)
                        VALUES ({0});
                    END
                    """,
                    new object[] { userId },
                    cancellationToken);
                break;

            case "admin":
                break;
        }
    }

    private async Task HandleOldRoleCleanupAsync(
        string userId,
        string oldRoleName,
        string newRoleName,
        CancellationToken cancellationToken)
    {
        if (string.Equals(oldRoleName, newRoleName, StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        switch (oldRoleName.ToLowerInvariant())
        {
            case "parent":
                var hasParentDependencies =
                    await _context.Children.AnyAsync(c => c.ParentId == userId, cancellationToken) ||
                    await _context.Bookings.AnyAsync(b => b.ParentId == userId, cancellationToken) ||
                    await _context.Questions.AnyAsync(q => q.ParentId == userId, cancellationToken) ||
                    await _context.QuestionLikes.AnyAsync(l => l.ParentId == userId, cancellationToken);

                if (hasParentDependencies)
                {
                    throw new InvalidOperationException("Cannot change role: parent has existing children, bookings, or community activity.");
                }

                await _context.Database.ExecuteSqlRawAsync(
                    "DELETE FROM dbo.parent WHERE Id = {0}",
                    new object[] { userId },
                    cancellationToken);
                break;

            case "doctor":
                var hasDoctorDependencies =
                    await _context.Children.AnyAsync(c => c.DoctorId == userId, cancellationToken) ||
                    await _context.Bookings.AnyAsync(b => b.DoctorId == userId, cancellationToken);

                if (hasDoctorDependencies)
                {
                    throw new InvalidOperationException("Cannot change role: doctor has linked children or bookings.");
                }

                await _context.Database.ExecuteSqlRawAsync(
                    "DELETE FROM dbo.doctor WHERE Id = {0}",
                    new object[] { userId },
                    cancellationToken);
                break;

            case "specialist":
                var hasSpecialistDependencies =
                    await _context.Children.AnyAsync(c => c.SpecialistId == userId, cancellationToken) ||
                    await _context.Exercises.AnyAsync(e => e.SpecialistId == userId, cancellationToken) ||
                    await _context.Assignments.AnyAsync(a => a.AssignedBy == userId, cancellationToken) ||
                    await _context.Answers.AnyAsync(a => a.SpecialistId == userId, cancellationToken);

                if (hasSpecialistDependencies)
                {
                    throw new InvalidOperationException("Cannot change role: specialist has linked children, exercises, assignments, or answers.");
                }

                await _context.Database.ExecuteSqlRawAsync(
                    "DELETE FROM dbo.specialist WHERE Id = {0}",
                    new object[] { userId },
                    cancellationToken);
                break;
        }
    }
}
