using Yassarnalak.Application.Common.Models;
using Yassarnalak.Application.Features.Bookings.DTOs;
using Yassarnalak.Domain.Enums;

namespace Yassarnalak.Application.Features.Bookings;

public interface IBookingService
{
    Task<BookingDto> CreateBookingAsync(
        string parentUserId,
        CreateBookingRequestDto dto,
        CancellationToken ct = default);

    Task<PagedResult<BookingDto>> GetMyBookingsAsync(
        string parentUserId,
        BookingStatus? status = null,
        int page = 1,
        int pageSize = 12,
        CancellationToken ct = default);

    Task<PagedResult<BookingDto>> GetDoctorBookingsAsync(
        string doctorUserId,
        BookingStatus? status = null,
        DateOnly? date = null,
        int page = 1,
        int pageSize = 12,
        CancellationToken ct = default);

    Task<DoctorDashboardSummaryDto> GetDoctorSummaryAsync(
        string doctorUserId,
        CancellationToken ct = default);

    Task<BookingDto> GetBookingByIdAsync(
        string userId,
        string? role,
        string bookingId,
        CancellationToken ct = default);

    Task<BookingDto> CancelBookingAsync(
        string userId,
        string? role,
        string bookingId,
        CancellationToken ct = default);

    Task<BookingDto> MarkExaminedAsync(
        string doctorUserId,
        string bookingId,
        CancellationToken ct = default);
}
