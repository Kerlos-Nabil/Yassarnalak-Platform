using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Yassarnalak.Application.Common.Models;
using Yassarnalak.Application.DTOs;
using Yassarnalak.Application.Interfaces;
using Yassarnalak.Domain.Entities;
using Yassarnalak.Domain.Enums;
using Yassarnalak.Domain.Interfaces;
namespace Yassarnalak.Application.Services;

public class AdminService : IAdminService
{
    private readonly IApplicationDbContext _context;
    private readonly IAuditLogger _auditLogger;

    public AdminService(IApplicationDbContext context, IAuditLogger auditLogger)
    {
        _context = context;
        _auditLogger = auditLogger;
    }

    public async Task<PagedResult<ProfessionalSummaryDto>> GetProfessionalsAsync(
        string? status = "pending",
        int page = 1,
        int pageSize = 12,
        CancellationToken cancellationToken = default)
    {
        page = page < 1 ? 1 : page;
        pageSize = pageSize < 1 ? 12 : Math.Min(pageSize, 50);

        VerificationStatus? parsedStatus = null;
        if (!string.IsNullOrWhiteSpace(status) &&
            Enum.TryParse<VerificationStatus>(status.Trim(), ignoreCase: true, out var enumStatus))
        {
            parsedStatus = enumStatus;
        }

        var doctorsQuery = _context.Doctors.AsNoTracking();
        var specialistsQuery = _context.Specialists.AsNoTracking();

        if (parsedStatus.HasValue)
        {
            doctorsQuery = doctorsQuery.Where(d => d.VerificationStatus == parsedStatus.Value);
            specialistsQuery = specialistsQuery.Where(s => s.VerificationStatus == parsedStatus.Value);
        }

        var doctorItems = await doctorsQuery
            .Select(d => new ProfessionalSummaryDto
            {
                Id = d.Id,
                FullName = d.FullName,
                Email = d.Email ?? string.Empty,
                RoleOrType = "doctor",
                Specialty = d.Specialty,
                LicenseNo = d.LicenseNo ?? string.Empty,
                Workplace = d.Workplace ?? string.Empty,
                Documents = new List<ProfessionalDocumentDto>(),
                Status = d.VerificationStatus.ToString().ToLowerInvariant(),
                CreatedAt = d.CreatedAt,
                SubmittedAt = d.CreatedAt
            })
            .ToListAsync(cancellationToken);

        var specialistItems = await specialistsQuery
            .Select(s => new ProfessionalSummaryDto
            {
                Id = s.Id,
                FullName = s.FullName,
                Email = s.Email ?? string.Empty,
                RoleOrType = "specialist",
                Specialty = s.Specialization,
                LicenseNo = s.LicenseNo ?? string.Empty,
                Workplace = s.Workplace ?? string.Empty,
                Documents = new List<ProfessionalDocumentDto>(),
                Status = s.VerificationStatus.ToString().ToLowerInvariant(),
                CreatedAt = s.CreatedAt,
                SubmittedAt = s.CreatedAt
            })
            .ToListAsync(cancellationToken);

        var combined = doctorItems
            .Concat(specialistItems)
            .OrderByDescending(x => x.SubmittedAt)
            .ToList();

        var totalCount = combined.Count;
        var totalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)pageSize);

        var items = combined
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return new PagedResult<ProfessionalSummaryDto>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = totalPages
        };
    }




    public async Task ApproveProfessionalAsync(
string adminId,
string professionalId,
CancellationToken cancellationToken = default)
    {
        var doctor = await _context.Doctors
            .FirstOrDefaultAsync(d => d.Id == professionalId, cancellationToken);

        if (doctor is not null)
        {
            doctor.VerificationStatus = VerificationStatus.Approved;
            doctor.RejectionReason = null;
            doctor.ReviewedBy = adminId;
            doctor.ReviewedAt = DateTimeOffset.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);
            await _auditLogger.LogAsync(
                adminId: adminId,
                action: "APPROVE_PROFESSIONAL",
                targetType: "Doctor",
                targetId: professionalId,
                details: $"Approved doctor '{professionalId}'.",
                cancellationToken: cancellationToken);

            return;
        }

        var specialist = await _context.Specialists
            .FirstOrDefaultAsync(s => s.Id == professionalId, cancellationToken);

        if (specialist is not null)
        {
            specialist.VerificationStatus = VerificationStatus.Approved;
            specialist.RejectionReason = null;
            specialist.ReviewedBy = adminId;
            specialist.ReviewedAt = DateTimeOffset.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);
            await _auditLogger.LogAsync(
                adminId: adminId,
                action: "APPROVE_PROFESSIONAL",
                targetType: "Specialist",
                targetId: professionalId,
                details: $"Approved specialist '{professionalId}'.",
                cancellationToken: cancellationToken);

            return;
        }
        throw new KeyNotFoundException($"Professional with id '{professionalId}' was not found.");
    }

    public async Task RejectProfessionalAsync(
        string adminId,
        string professionalId,
        string reason,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(reason))
        {
            throw new ArgumentException("Rejection reason is required.", nameof(reason));
        }

        var cleanReason = reason.Trim();

        var doctor = await _context.Doctors
            .FirstOrDefaultAsync(d => d.Id == professionalId, cancellationToken);

        if (doctor is not null)
        {
            doctor.VerificationStatus = VerificationStatus.Rejected;
            doctor.RejectionReason = cleanReason;
            doctor.ReviewedBy = adminId;
            doctor.ReviewedAt = DateTimeOffset.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);
            await _auditLogger.LogAsync(
                adminId: adminId,
                action: "REJECT_PROFESSIONAL",
                targetType: "Doctor",
                targetId: professionalId,
                details: $"Rejected doctor '{professionalId}'. Reason: {cleanReason}",
                cancellationToken: cancellationToken);

            return;
        }

        var specialist = await _context.Specialists
            .FirstOrDefaultAsync(s => s.Id == professionalId, cancellationToken);

        if (specialist is not null)
        {
            specialist.VerificationStatus = VerificationStatus.Rejected;
            specialist.RejectionReason = cleanReason;
            specialist.ReviewedBy = adminId;
            specialist.ReviewedAt = DateTimeOffset.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);
            await _auditLogger.LogAsync(
                adminId: adminId,
                action: "REJECT_PROFESSIONAL",
                targetType: "Specialist",
                targetId: professionalId,
                details: $"Rejected specialist '{professionalId}'. Reason: {cleanReason}",
                cancellationToken: cancellationToken);

            return;
        }

        throw new KeyNotFoundException($"Professional with id '{professionalId}' was not found.");
    }

    public async Task<PagedResult<AdminUserDto>> GetUsersAsync(
       string? role,
       bool? isActive,
       string? status,
       string? search,
       int page = 1,
       int pageSize = 12,
       CancellationToken cancellationToken = default)
    {
        page = page < 1 ? 1 : page;
        pageSize = pageSize < 1 ? 12 : Math.Min(pageSize, 50);

        var query = _context.Users.AsNoTracking().AsQueryable();

        if (isActive.HasValue)
        {
            query = query.Where(u => u.IsActive == isActive.Value);
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            if (!Enum.TryParse<UserStatus>(status.Trim(), ignoreCase: true, out var parsedStatus))
            {
                throw new ArgumentException($"Invalid user status '{status}'.", nameof(status));
            }

            query = query.Where(u => u.Status == parsedStatus);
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

        var totalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)pageSize);

        return new PagedResult<AdminUserDto>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = totalPages
        };
    }

    public async Task DisableUserAsync(
          string adminId,
          string targetUserId,
          string reason,
          CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(reason))
        {
            throw new ArgumentException("Disable reason is required.", nameof(reason));
        }

        if (string.Equals(adminId, targetUserId, StringComparison.Ordinal))
        {
            throw new InvalidOperationException("Admins cannot disable their own account.");
        }

        var cleanReason = reason.Trim();

        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == targetUserId, cancellationToken)
            ?? throw new KeyNotFoundException($"User with id '{targetUserId}' was not found.");

        user.IsActive = false;
        user.Status = UserStatus.Inactive;
        await _context.SaveChangesAsync(cancellationToken);

        await _auditLogger.LogAsync(
            adminId: adminId,
            action: "DISABLE_USER",
            targetType: "User",
            targetId: targetUserId,
            details: $"Disabled user '{targetUserId}'. Reason: {cleanReason}",
            cancellationToken: cancellationToken);
    }

    public async Task EnableUserAsync(
        string adminId,
        string targetUserId,
        CancellationToken cancellationToken = default)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == targetUserId, cancellationToken)
            ?? throw new KeyNotFoundException($"User with id '{targetUserId}' was not found.");

        user.IsActive = true;
        user.Status = UserStatus.Active;
        await _context.SaveChangesAsync(cancellationToken);

        await _auditLogger.LogAsync(
            adminId: adminId,
            action: "ENABLE_USER",
            targetType: "User",
            targetId: targetUserId,
            details: $"Enabled user '{targetUserId}'.",
            cancellationToken: cancellationToken);
    }

    public async Task<PagedResult<AuditLogDto>> GetAuditLogsAsync(
    string? adminId = null,
    string? action = null,
    DateTimeOffset? from = null,
    DateTimeOffset? to = null,
    int page = 1,
    int pageSize = 12,
    CancellationToken cancellationToken = default)
    {
        page = page < 1 ? 1 : page;
        pageSize = pageSize < 1 ? 12 : Math.Min(pageSize, 50);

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

        var totalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)pageSize);

        return new PagedResult<AuditLogDto>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = totalPages
        };
    }


    public async Task<AdminAnalyticsOverviewDto> GetAnalyticsOverviewAsync(
        CancellationToken cancellationToken = default)
    {
        // 1. عدد المستخدمين حسب الرول (UsersByRole)
        var usersByRole = await (
            from ur in _context.UserRoles.AsNoTracking()
            join r in _context.Roles.AsNoTracking() on ur.RoleId equals r.Id
            group ur by (r.Name ?? "Unknown") into g
            select new { RoleName = g.Key, Count = g.Count() }
        ).ToDictionaryAsync(x => x.RoleName, x => x.Count, cancellationToken);

        // 2. المحترفون الموثّقون والمعلّقون من جداول Doctors و Specialists مباشرة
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

        var verifiedProfessionals = approvedDoctors + approvedSpecialists;
        var pendingProfessionals = pendingDoctors + pendingSpecialists;

        // 3. إجمالي الأطفال والتمارين (راجع أسماء الـ DbSets والخصائص حسب الموديل عندك)
        var totalChildren = await _context.Children
            .AsNoTracking()
            .CountAsync(cancellationToken);

        var exercisesByStatus = await _context.Exercises
            .AsNoTracking()
            .GroupBy(e => e.Status.ToString())
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Status, x => x.Count, cancellationToken);

        return new AdminAnalyticsOverviewDto
        {
            UsersByRole = usersByRole,
            VerifiedProfessionals = verifiedProfessionals,
            PendingProfessionals = pendingProfessionals,
            TotalChildren = totalChildren,
            ExercisesByStatus = exercisesByStatus
        };
    }
    public async Task<AdminAnalyticsTimeseriesDto> GetAnalyticsTimeseriesAsync(
    string metric,
    DateTimeOffset? from = null,
    DateTimeOffset? to = null,
    CancellationToken cancellationToken = default)
    {
        var normalizedMetric = (metric ?? string.Empty).Trim().ToLowerInvariant();
        if (normalizedMetric is not ("attempts" or "accuracy" or "registrations"))
        {
            throw new ArgumentException("Invalid metric. Supported values: attempts, accuracy, registrations.", nameof(metric));
        }

        var endDate = to ?? DateTimeOffset.UtcNow;
        var startDate = from ?? endDate.AddDays(-14);

        if (startDate > endDate)
        {
            throw new ArgumentException("'from' date cannot be greater than 'to' date.", nameof(from));
        }

        var points = new List<TimeseriesPointDto>();

        if (normalizedMetric == "registrations")
        {
            // ملاحظة: لو حقل التاريخ في ApplicationUser اسمه مختلف عن CreatedAt (أو مش موجود) قولي اسمه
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

            points = grouped.Select(x => new TimeseriesPointDto
            {
                Date = x.Day.ToString("yyyy-MM-dd"),
                Value = x.Value
            }).ToList();
        }

        return new AdminAnalyticsTimeseriesDto
        {
            Metric = normalizedMetric,
            From = startDate,
            To = endDate,
            Points = points
        };
    }


    public async Task UpdateUserRoleAsync(
      string adminId,
      string targetUserId,
      string newRole,
      CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(newRole))
        {
            throw new ArgumentException("Role is required.", nameof(newRole));
        }

        if (string.Equals(adminId, targetUserId, StringComparison.Ordinal))
        {
            throw new InvalidOperationException("Admins cannot change their own role.");
        }

        var normalizedRole = newRole.Trim();

        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == targetUserId, cancellationToken)
            ?? throw new KeyNotFoundException($"User with id '{targetUserId}' was not found.");

        var roleEntity = await _context.Roles
            .FirstOrDefaultAsync(r => r.Name != null && r.Name.ToLower() == normalizedRole.ToLower(), cancellationToken)
            ?? throw new ArgumentException($"Role '{normalizedRole}' does not exist.", nameof(newRole));

        var existingUserRoles = await _context.UserRoles
            .Where(ur => ur.UserId == user.Id)
            .ToListAsync(cancellationToken);

        if (existingUserRoles.Count == 1 && existingUserRoles[0].RoleId == roleEntity.Id)
        {
            return;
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

        await _auditLogger.LogAsync(
            adminId: adminId,
            action: "UPDATE_USER_ROLE",
            targetType: "User",
            targetId: targetUserId,
            details: $"Changed role for user '{targetUserId}' to [{roleEntity.Name}].",
            cancellationToken: cancellationToken);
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
                    INSERT INTO dbo.doctor (Id, specialty, verification_status, Price)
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