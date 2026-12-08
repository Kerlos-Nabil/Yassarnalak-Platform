using System;
using System.Collections.Generic;
using System.Text;
using Yassarnalak.Application.DTOs;
using Yassarnalak.Application.Common.Models;
namespace Yassarnalak.Application.Interfaces
{
    public interface IAdminService
    {
        Task<PagedResult<ProfessionalSummaryDto>> GetProfessionalsAsync(
            string? status = "pending",
        int page = 1,
        int pageSize = 12,
        CancellationToken cancellationToken = default);

        Task ApproveProfessionalAsync(
            string adminId,
            string professionalId,
            CancellationToken cancellationToken = default);
        Task RejectProfessionalAsync(
            string adminId,
            string professionalId,
            string reason,
            CancellationToken cancellationToken = default);

        Task<PagedResult<AdminUserDto>> GetUsersAsync(
            string? role,
            bool? isActive,
            string? status,
            string? search,
            int page = 1,
            int pageSize = 12,
            CancellationToken cancellationToken = default);




        Task DisableUserAsync(
    string adminId,
    string targetUserId,
    string reason,
    CancellationToken cancellationToken = default);

        Task EnableUserAsync(
            string adminId,
            string targetUserId,
            CancellationToken cancellationToken = default);


        Task<PagedResult<AuditLogDto>> GetAuditLogsAsync(
    string? adminId = null,
    string? action = null,
    DateTimeOffset? from = null,
    DateTimeOffset? to = null,
    int page = 1,
    int pageSize = 12,
    CancellationToken cancellationToken = default);



        Task<AdminAnalyticsOverviewDto> GetAnalyticsOverviewAsync(CancellationToken cancellationToken = default);

        Task<AdminAnalyticsTimeseriesDto> GetAnalyticsTimeseriesAsync(
    string metric,
    DateTimeOffset? from = null,
    DateTimeOffset? to = null,
    CancellationToken cancellationToken = default);


        Task UpdateUserRoleAsync(
    string adminId,
    string targetUserId,
    string newRole,
    CancellationToken cancellationToken = default);


    }
}
