using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Yassarnalak.Application.Features.Bookings.DTOs;
using Yassarnalak.Application.Interfaces;
using Yassarnalak.Domain.Entities;
using Yassarnalak.Domain.Enums;
using Yassarnalak.Domain.Exceptions;
using Yassarnalak.Infrastructure.Persistence.Context;

namespace Yassarnalak.Infrastructure.Repositories;

public class BookingRepository : IBookingRepository
{
    private static readonly Expression<Func<Booking, BookingDto>> Projection = b => new BookingDto
    {
        Id = b.Id,
        ChildId = b.ChildId,
        ChildName = b.Child.FullName,
        ChildBirthDate = b.Child.BirthDate,
        ParentId = b.ParentId,
        ParentName = b.Parent.FullName,
        ParentPhone = b.Parent.PhoneNumber,
        DoctorId = b.DoctorId,
        DoctorName = b.Doctor.FullName,
        DoctorSpecialty = b.Doctor.Specialty,
        ClinicName = b.Doctor.ClinicName,
        ClinicAddress = b.Doctor.ClinicAddress,
        Price = b.Doctor.Price,
        Date = b.Date.ToString("yyyy-MM-dd"),
        Slot = b.Slot,
        Status = b.Status,
        Notes = b.Notes,
        CreatedAt = b.CreatedAt,
        CancelledAt = b.CancelledAt
    };

    private readonly ApplicationDbContext _context;

    public BookingRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public Task<Parent?> GetParentByIdReadOnlyAsync(string parentId, CancellationToken cancellationToken = default) =>
        _context.Parents
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == parentId, cancellationToken);

    public Task<bool> IsSlotTakenAsync(string doctorId, DateOnly date, string slot, CancellationToken cancellationToken = default) =>
        _context.Bookings
            .AsNoTracking()
            .AnyAsync(b =>
                b.DoctorId == doctorId &&
                b.Date == date &&
                b.Slot == slot &&
                b.Status != BookingStatus.Cancelled, cancellationToken);

    public Task<bool> HasConfirmedBookingForChildAsync(
        string parentId,
        string childId,
        string doctorId,
        CancellationToken cancellationToken = default) =>
        _context.Bookings
            .AsNoTracking()
            .AnyAsync(b =>
                b.ParentId == parentId &&
                b.ChildId == childId &&
                b.DoctorId == doctorId &&
                b.Status == BookingStatus.Confirmed, cancellationToken);

    public async Task<List<(string DoctorId, DateOnly Date, string Slot)>> GetTakenSlotsForDoctorsAsync(
        IReadOnlyCollection<string> doctorIds,
        DateOnly startDate,
        DateOnly endDate,
        CancellationToken cancellationToken = default)
    {
        if (doctorIds.Count == 0)
        {
            return [];
        }

        var rows = await _context.Bookings
            .AsNoTracking()
            .Where(b => doctorIds.Contains(b.DoctorId)
                && b.Status != BookingStatus.Cancelled
                && b.Date >= startDate
                && b.Date <= endDate)
            .Select(b => new { b.DoctorId, b.Date, b.Slot })
            .ToListAsync(cancellationToken);

        return rows.Select(x => (x.DoctorId, x.Date, x.Slot)).ToList();
    }

    public async Task<List<(DateOnly Date, string Slot)>> GetTakenSlotsForDoctorAsync(
        string doctorId,
        DateOnly startDate,
        DateOnly endDate,
        CancellationToken cancellationToken = default)
    {
        var rows = await _context.Bookings
            .AsNoTracking()
            .Where(b => b.DoctorId == doctorId
                && b.Status != BookingStatus.Cancelled
                && b.Date >= startDate
                && b.Date <= endDate)
            .Select(b => new { b.Date, b.Slot })
            .ToListAsync(cancellationToken);

        return rows.Select(x => (x.Date, x.Slot)).ToList();
    }

    public async Task CreateBookingAsync(Booking booking, CancellationToken cancellationToken = default)
    {
        _context.Bookings.Add(booking);
        try
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            throw new ConflictException(
                "This appointment slot is no longer available or you already have an active booking with this doctor.");
        }
    }

    public Task<Booking?> GetByIdWithDetailsAsync(string bookingId, CancellationToken cancellationToken = default) =>
        _context.Bookings
            .Include(b => b.Child)
            .Include(b => b.Parent)
            .Include(b => b.Doctor)
            .FirstOrDefaultAsync(b => b.Id == bookingId, cancellationToken);

    public Task<BookingDto?> GetDetailDtoByIdAsync(string bookingId, CancellationToken cancellationToken = default) =>
        _context.Bookings
            .AsNoTracking()
            .Where(b => b.Id == bookingId)
            .Select(Projection)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<(List<BookingDto> Items, int TotalCount)> GetParentBookingsPageAsync(
        string parentId,
        BookingStatus? status,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Bookings
            .AsNoTracking()
            .Where(b => b.ParentId == parentId);

        if (status.HasValue)
        {
            query = query.Where(b => b.Status == status.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(b => b.Date)
            .ThenByDescending(b => b.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(Projection)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<(List<BookingDto> Items, int TotalCount)> GetDoctorBookingsPageAsync(
        string doctorId,
        BookingStatus? status,
        DateOnly? date,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Bookings
            .AsNoTracking()
            .Where(b => b.DoctorId == doctorId);

        if (status.HasValue)
        {
            query = query.Where(b => b.Status == status.Value);
        }

        if (date.HasValue)
        {
            query = query.Where(b => b.Date == date.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var ordered = status == BookingStatus.Confirmed
            ? query.OrderBy(b => b.Date).ThenBy(b => b.Slot)
            : query.OrderByDescending(b => b.Date).ThenByDescending(b => b.CreatedAt);

        var items = await ordered
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(Projection)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<List<(BookingStatus Status, int Count)>> GetDoctorStatusCountsAsync(
        string doctorId,
        CancellationToken cancellationToken = default)
    {
        var rows = await _context.Bookings
            .AsNoTracking()
            .Where(b => b.DoctorId == doctorId)
            .GroupBy(b => b.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);

        return rows.Select(x => (x.Status, x.Count)).ToList();
    }
}
