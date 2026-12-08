using Yassarnalak.Application.Common.Models;
using Yassarnalak.Application.Features.Bookings.DTOs;

namespace Yassarnalak.Application.Features.Bookings;

public interface IDoctorDirectoryService
{
    Task<PagedResult<DoctorSummaryDto>> GetApprovedDoctorsAsync(
        string? governorate = null,
        string? area = null,
        string? specialty = null,
        string? search = null,
        string? sort = null,
        int page = 1,
        int pageSize = 12,
        CancellationToken ct = default);

    Task<DoctorDetailDto> GetApprovedDoctorByIdAsync(string doctorId, CancellationToken ct = default);

    Task<List<DoctorAvailabilityDayDto>> GetDoctorAvailabilityAsync(
        string doctorId,
        int days = 6,
        CancellationToken ct = default);

    Task<DoctorDetailDto> GetMyScheduleAsync(string doctorUserId, CancellationToken ct = default);

    Task<DoctorDetailDto> UpdateMyScheduleAsync(
        string doctorUserId,
        UpdateDoctorScheduleRequestDto dto,
        CancellationToken ct = default);
}
