using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Yassarnalak.Application.Common.Models;
using Yassarnalak.Application.DTOs;
using Yassarnalak.Application.Interfaces;
using Yassarnalak.Domain.Enums;

namespace Yassarnalak.Application.Services;

public class AdminService : IAdminService
{
    private readonly IApplicationDbContext _context;

    public AdminService(IApplicationDbContext context)
    {
        _context = context;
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

        var doctor = await _context.Doctors
            .FirstOrDefaultAsync(d => d.Id == professionalId, cancellationToken);

        if (doctor is not null)
        {
            doctor.VerificationStatus = VerificationStatus.Rejected;
            doctor.RejectionReason = reason.Trim();
            doctor.ReviewedBy = adminId;
            doctor.ReviewedAt = DateTimeOffset.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);
            return;
        }

        var specialist = await _context.Specialists
            .FirstOrDefaultAsync(s => s.Id == professionalId, cancellationToken);

        if (specialist is not null)
        {
            specialist.VerificationStatus = VerificationStatus.Rejected;
            specialist.RejectionReason = reason.Trim();
            specialist.ReviewedBy = adminId;
            specialist.ReviewedAt = DateTimeOffset.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);
            return;
        }

        throw new KeyNotFoundException($"Professional with id '{professionalId}' was not found.");
    }


    public async Task<PagedResult<AdminUserDto>> GetUsersAsync(
       string? role,
       string? status,
       string? search,
       int page = 1,
       int pageSize = 12,
       CancellationToken cancellationToken = default)
    {
        page = page < 1 ? 1 : page;
        pageSize = pageSize < 1 ? 12 : Math.Min(pageSize, 50);

        var query = _context.Users.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(status))
        {
            var normalizedStatus = status.Trim().ToLowerInvariant();
            query = query.Where(u => u.Status.ToString().ToLower() == normalizedStatus);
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

        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == targetUserId, cancellationToken)
            ?? throw new KeyNotFoundException($"User with id '{targetUserId}' was not found.");

        user.IsActive = false;
        await _context.SaveChangesAsync(cancellationToken);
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
        await _context.SaveChangesAsync(cancellationToken);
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
            TargetType = log.TargetType,
            TargetId = log.TargetId,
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


    public async Task<AdminAnalyticsOverviewDto> GetAnalyticsOverviewAsync(CancellationToken cancellationToken = default)
    {
        var usersByRoleList = await (
            from ur in _context.UserRoles.AsNoTracking()
            join r in _context.Roles.AsNoTracking() on ur.RoleId equals r.Id
            group ur by (r.Name ?? "Unknown").ToLower() into g
            select new { Role = g.Key, Count = g.Count() }
        ).ToListAsync(cancellationToken);

        var usersByRole = usersByRoleList.ToDictionary(x => x.Role, x => x.Count);

        var verifiedProfessionals = await _context.Users
            .AsNoTracking()
            .CountAsync(u => u.IsActive, cancellationToken);

        var pendingProfessionals = await _context.Users
            .AsNoTracking()
            .CountAsync(u => !u.IsActive, cancellationToken);

        var totalChildren = await _context.Children
            .AsNoTracking()
            .CountAsync(cancellationToken);

        return new AdminAnalyticsOverviewDto
        {
            UsersByRole = usersByRole,
            VerifiedProfessionals = verifiedProfessionals,
            PendingProfessionals = pendingProfessionals,
            TotalChildren = totalChildren,
            ExercisesByStatus = new Dictionary<string, int>(),
            AssignmentsTotal = 0,
            AssignmentsCompleted = 0,
            CompletionRate = 0.0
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

}