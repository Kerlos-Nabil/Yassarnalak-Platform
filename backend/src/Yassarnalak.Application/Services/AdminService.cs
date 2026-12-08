using Yassarnalak.Application.Common.Models;
using Yassarnalak.Application.DTOs;
using Yassarnalak.Application.Interfaces;
using Yassarnalak.Domain.Enums;
using Yassarnalak.Domain.Interfaces;

namespace Yassarnalak.Application.Services;

public class AdminService : IAdminService
{
    private readonly IAdminRepository _adminRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuditLogger _auditLogger;

    public AdminService(
        IAdminRepository adminRepository,
        IUnitOfWork unitOfWork,
        IAuditLogger auditLogger)
    {
        _adminRepository = adminRepository;
        _unitOfWork = unitOfWork;
        _auditLogger = auditLogger;
    }

    public Task<PagedResult<ProfessionalSummaryDto>> GetProfessionalsAsync(
        string? status = "pending",
        int page = 1,
        int pageSize = 12,
        CancellationToken cancellationToken = default)
    {
        page = page < 1 ? 1 : page;
        pageSize = pageSize < 1 ? 12 : Math.Min(pageSize, 50);

        VerificationStatus? parsedStatus = null;
        if (!string.IsNullOrWhiteSpace(status))
        {
            if (!Enum.TryParse<VerificationStatus>(status.Trim(), ignoreCase: true, out var enumStatus))
            {
                throw new ArgumentException($"Invalid verification status '{status}'.", nameof(status));
            }

            parsedStatus = enumStatus;
        }

        return _adminRepository.GetProfessionalsPageAsync(parsedStatus, page, pageSize, cancellationToken);
    }

    public async Task ApproveProfessionalAsync(
        string adminId,
        string professionalId,
        CancellationToken cancellationToken = default)
    {
        var doctor = await _adminRepository.GetDoctorByIdAsync(professionalId, cancellationToken);
        if (doctor is not null)
        {
            doctor.VerificationStatus = VerificationStatus.Approved;
            doctor.RejectionReason = null;
            doctor.ReviewedBy = adminId;
            doctor.ReviewedAt = DateTimeOffset.UtcNow;

            await _auditLogger.LogAsync(
                adminId: adminId,
                action: "APPROVE_PROFESSIONAL",
                targetType: "Doctor",
                targetId: professionalId,
                details: $"Approved doctor '{professionalId}'.",
                cancellationToken: cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return;
        }

        var specialist = await _adminRepository.GetSpecialistByIdAsync(professionalId, cancellationToken);
        if (specialist is not null)
        {
            specialist.VerificationStatus = VerificationStatus.Approved;
            specialist.RejectionReason = null;
            specialist.ReviewedBy = adminId;
            specialist.ReviewedAt = DateTimeOffset.UtcNow;

            await _auditLogger.LogAsync(
                adminId: adminId,
                action: "APPROVE_PROFESSIONAL",
                targetType: "Specialist",
                targetId: professionalId,
                details: $"Approved specialist '{professionalId}'.",
                cancellationToken: cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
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

        var doctor = await _adminRepository.GetDoctorByIdAsync(professionalId, cancellationToken);
        if (doctor is not null)
        {
            doctor.VerificationStatus = VerificationStatus.Rejected;
            doctor.RejectionReason = cleanReason;
            doctor.ReviewedBy = adminId;
            doctor.ReviewedAt = DateTimeOffset.UtcNow;

            await _auditLogger.LogAsync(
                adminId: adminId,
                action: "REJECT_PROFESSIONAL",
                targetType: "Doctor",
                targetId: professionalId,
                details: $"Rejected doctor '{professionalId}'. Reason: {cleanReason}",
                cancellationToken: cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return;
        }

        var specialist = await _adminRepository.GetSpecialistByIdAsync(professionalId, cancellationToken);
        if (specialist is not null)
        {
            specialist.VerificationStatus = VerificationStatus.Rejected;
            specialist.RejectionReason = cleanReason;
            specialist.ReviewedBy = adminId;
            specialist.ReviewedAt = DateTimeOffset.UtcNow;

            await _auditLogger.LogAsync(
                adminId: adminId,
                action: "REJECT_PROFESSIONAL",
                targetType: "Specialist",
                targetId: professionalId,
                details: $"Rejected specialist '{professionalId}'. Reason: {cleanReason}",
                cancellationToken: cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return;
        }

        throw new KeyNotFoundException($"Professional with id '{professionalId}' was not found.");
    }

    public Task<PagedResult<AdminUserDto>> GetUsersAsync(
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

        UserStatus? parsedStatus = null;
        if (!string.IsNullOrWhiteSpace(status))
        {
            if (!Enum.TryParse<UserStatus>(status.Trim(), ignoreCase: true, out var enumStatus))
            {
                throw new ArgumentException($"Invalid user status '{status}'.", nameof(status));
            }

            parsedStatus = enumStatus;
        }

        return _adminRepository.GetUsersPageAsync(role, isActive, parsedStatus, search, page, pageSize, cancellationToken);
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

        var user = await _adminRepository.GetUserByIdAsync(targetUserId, cancellationToken)
            ?? throw new KeyNotFoundException($"User with id '{targetUserId}' was not found.");

        user.IsActive = false;
        user.Status = UserStatus.Inactive;

        await _auditLogger.LogAsync(
            adminId: adminId,
            action: "DISABLE_USER",
            targetType: "User",
            targetId: targetUserId,
            details: $"Disabled user '{targetUserId}'. Reason: {cleanReason}",
            cancellationToken: cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task EnableUserAsync(
        string adminId,
        string targetUserId,
        CancellationToken cancellationToken = default)
    {
        var user = await _adminRepository.GetUserByIdAsync(targetUserId, cancellationToken)
            ?? throw new KeyNotFoundException($"User with id '{targetUserId}' was not found.");

        user.IsActive = true;
        user.Status = UserStatus.Active;

        await _auditLogger.LogAsync(
            adminId: adminId,
            action: "ENABLE_USER",
            targetType: "User",
            targetId: targetUserId,
            details: $"Enabled user '{targetUserId}'.",
            cancellationToken: cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public Task<PagedResult<AuditLogDto>> GetAuditLogsAsync(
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

        return _adminRepository.GetAuditLogsPageAsync(adminId, action, from, to, page, pageSize, cancellationToken);
    }

    public Task<AdminAnalyticsOverviewDto> GetAnalyticsOverviewAsync(CancellationToken cancellationToken = default) =>
        _adminRepository.GetAnalyticsOverviewAsync(cancellationToken);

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

        var points = normalizedMetric == "registrations"
            ? await _adminRepository.GetRegistrationTimeseriesAsync(startDate, endDate, cancellationToken)
            : new List<TimeseriesPointDto>();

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

        var resolvedRoleName = await _adminRepository.UpdateUserRoleAsync(targetUserId, newRole.Trim(), cancellationToken);
        if (resolvedRoleName is null)
        {
            return;
        }

        await _auditLogger.LogAsync(
            adminId: adminId,
            action: "UPDATE_USER_ROLE",
            targetType: "User",
            targetId: targetUserId,
            details: $"Changed role for user '{targetUserId}' to [{resolvedRoleName}].",
            cancellationToken: cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}