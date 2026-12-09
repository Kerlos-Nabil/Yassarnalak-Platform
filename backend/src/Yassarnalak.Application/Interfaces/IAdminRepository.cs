using Yassarnalak.Application.Common.Models;
using Yassarnalak.Application.DTOs;
using Yassarnalak.Domain.Entities;
using Yassarnalak.Domain.Enums;

namespace Yassarnalak.Application.Interfaces;

public interface IAdminRepository
{
    Task<PagedResult<ProfessionalSummaryDto>> GetProfessionalsPageAsync(
        VerificationStatus? status,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<Doctor?> GetDoctorByIdAsync(string professionalId, CancellationToken cancellationToken = default);

    Task<Specialist?> GetSpecialistByIdAsync(string professionalId, CancellationToken cancellationToken = default);

    Task<PagedResult<AdminUserDto>> GetUsersPageAsync(
        string? role,
        bool? isActive,
        UserStatus? status,
        string? search,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<ApplicationUser?> GetUserByIdAsync(string userId, CancellationToken cancellationToken = default);

    Task<PagedResult<AuditLogDto>> GetAuditLogsPageAsync(
        string? adminId,
        string? action,
        DateTimeOffset? from,
        DateTimeOffset? to,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<AdminAnalyticsOverviewDto> GetAnalyticsOverviewAsync(CancellationToken cancellationToken = default);

    Task<List<TimeseriesPointDto>> GetRegistrationTimeseriesAsync(
        DateTimeOffset startDate,
        DateTimeOffset endDate,
        CancellationToken cancellationToken = default);

    Task<string?> UpdateUserRoleAsync(
        string targetUserId,
        string normalizedRole,
        CancellationToken cancellationToken = default);
}
