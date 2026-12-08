using Yassarnalak.Application.Features.Bookings.DTOs;
using Yassarnalak.Domain.Entities;
using Yassarnalak.Domain.Enums;

namespace Yassarnalak.Application.Interfaces;

public interface IBookingRepository
{
    Task<Parent?> GetParentByIdReadOnlyAsync(string parentId, CancellationToken cancellationToken = default);

    Task<bool> IsSlotTakenAsync(string doctorId, DateOnly date, string slot, CancellationToken cancellationToken = default);

    Task<bool> HasConfirmedBookingForChildAsync(
        string parentId,
        string childId,
        string doctorId,
        CancellationToken cancellationToken = default);

    Task<List<(string DoctorId, DateOnly Date, string Slot)>> GetTakenSlotsForDoctorsAsync(
        IReadOnlyCollection<string> doctorIds,
        DateOnly startDate,
        DateOnly endDate,
        CancellationToken cancellationToken = default);

    Task<List<(DateOnly Date, string Slot)>> GetTakenSlotsForDoctorAsync(
        string doctorId,
        DateOnly startDate,
        DateOnly endDate,
        CancellationToken cancellationToken = default);

    Task CreateBookingAsync(Booking booking, CancellationToken cancellationToken = default);

    Task<Booking?> GetByIdWithDetailsAsync(string bookingId, CancellationToken cancellationToken = default);

    Task<BookingDto?> GetDetailDtoByIdAsync(string bookingId, CancellationToken cancellationToken = default);

    Task<(List<BookingDto> Items, int TotalCount)> GetParentBookingsPageAsync(
        string parentId,
        BookingStatus? status,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<(List<BookingDto> Items, int TotalCount)> GetDoctorBookingsPageAsync(
        string doctorId,
        BookingStatus? status,
        DateOnly? date,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<List<(BookingStatus Status, int Count)>> GetDoctorStatusCountsAsync(
        string doctorId,
        CancellationToken cancellationToken = default);
}
