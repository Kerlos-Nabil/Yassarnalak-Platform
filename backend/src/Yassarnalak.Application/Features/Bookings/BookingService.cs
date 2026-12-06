using Microsoft.EntityFrameworkCore;
using Yassarnalak.Application.Common.Models;
using Yassarnalak.Application.Features.Bookings.DTOs;
using Yassarnalak.Application.Features.Bookings.Validators;
using Yassarnalak.Application.Interfaces;
using Yassarnalak.Domain.Entities;
using Yassarnalak.Domain.Enums;
using Yassarnalak.Domain.Exceptions;

namespace Yassarnalak.Application.Features.Bookings;

public class BookingService : IBookingService
{
    private readonly IApplicationDbContext _db;

    public BookingService(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<BookingDto> CreateBookingAsync(
        string parentUserId,
        CreateBookingRequestDto dto,
        CancellationToken ct = default)
    {
        var parent = await RequireActiveParentAsync(parentUserId, ct);
        var (childId, doctorId, date, slot, notes) = BookingInputValidator.ValidateCreateBooking(dto);

        var child = await _db.Children
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == childId && c.ParentId == parent.Id && c.IsActive, ct)
            ?? throw new NotFoundException("Child not found.");

        var doctor = await _db.Doctors
            .AsNoTracking()
            .FirstOrDefaultAsync(d =>
                d.Id == doctorId &&
                d.IsActive &&
                d.VerificationStatus == VerificationStatus.Approved, ct)
            ?? throw new NotFoundException("Doctor not found.");

        var workDays = DoctorScheduleHelper.ParseWorkDays(doctor.WorkDaysJson);
        var slots = DoctorScheduleHelper.ParseSlots(doctor.SlotsJson);

        if (!workDays.Contains((int)date.DayOfWeek))
        {
            throw new ValidationException("Selected date is not within the doctor's working days.",
                new Dictionary<string, string[]>
                {
                    ["date"] = ["Doctor does not work on this day."]
                });
        }

        if (!slots.Contains(slot, StringComparer.Ordinal))
        {
            throw new ValidationException("Selected slot is not offered by this doctor.",
                new Dictionary<string, string[]>
                {
                    ["slot"] = ["Invalid time slot for this doctor."]
                });
        }

        var slotTaken = await _db.Bookings
            .AnyAsync(b =>
                b.DoctorId == doctor.Id &&
                b.Date == date &&
                b.Slot == slot &&
                b.Status != BookingStatus.Cancelled, ct);

        if (slotTaken)
        {
            throw new ConflictException("This appointment slot has already been booked.");
        }

        var duplicateForChild = await _db.Bookings
            .AnyAsync(b =>
                b.ParentId == parent.Id &&
                b.ChildId == child.Id &&
                b.DoctorId == doctor.Id &&
                b.Status == BookingStatus.Confirmed, ct);

        if (duplicateForChild)
        {
            throw new ConflictException("You already have a confirmed booking with this doctor for this child.");
        }

        var booking = new Booking
        {
            ParentId = parent.Id,
            ChildId = child.Id,
            DoctorId = doctor.Id,
            Date = date,
            Slot = slot,
            Status = BookingStatus.Confirmed,
            Notes = notes,
            CreatedAt = DateTimeOffset.UtcNow
        };

        _db.Bookings.Add(booking);

        try
        {
            await _db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            throw new ConflictException("This appointment slot is no longer available or you already have an active booking with this doctor.");
        }

        return new BookingDto
        {
            Id = booking.Id,
            ChildId = child.Id,
            ChildName = child.FullName,
            ChildBirthDate = child.BirthDate,
            ParentId = parent.Id,
            ParentName = parent.FullName,
            ParentPhone = parent.PhoneNumber,
            DoctorId = doctor.Id,
            DoctorName = doctor.FullName,
            DoctorSpecialty = doctor.Specialty,
            ClinicName = doctor.ClinicName,
            ClinicAddress = doctor.ClinicAddress,
            Price = doctor.Price,
            Date = booking.Date.ToString("yyyy-MM-dd"),
            Slot = booking.Slot,
            Status = booking.Status,
            Notes = booking.Notes,
            CreatedAt = booking.CreatedAt,
            CancelledAt = booking.CancelledAt
        };
    }

    public async Task<PagedResult<BookingDto>> GetMyBookingsAsync(
        string parentUserId,
        BookingStatus? status = null,
        int page = 1,
        int pageSize = 12,
        CancellationToken ct = default)
    {
        var parent = await RequireActiveParentAsync(parentUserId, ct);
        var (normalizedPage, normalizedPageSize) = BookingInputValidator.NormalizePagination(page, pageSize);

        var query = _db.Bookings
            .AsNoTracking()
            .Where(b => b.ParentId == parent.Id);

        if (status.HasValue)
        {
            query = query.Where(b => b.Status == status.Value);
        }

        var totalCount = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(b => b.Date)
            .ThenByDescending(b => b.CreatedAt)
            .Skip((normalizedPage - 1) * normalizedPageSize)
            .Take(normalizedPageSize)
            .Select(b => new BookingDto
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
            })
            .ToListAsync(ct);

        return PagedResult<BookingDto>.Create(items, normalizedPage, normalizedPageSize, totalCount);
    }

    public async Task<PagedResult<BookingDto>> GetDoctorBookingsAsync(
        string doctorUserId,
        BookingStatus? status = null,
        DateOnly? date = null,
        int page = 1,
        int pageSize = 12,
        CancellationToken ct = default)
    {
        var doctor = await RequireApprovedDoctorAsync(doctorUserId, ct);
        var (normalizedPage, normalizedPageSize) = BookingInputValidator.NormalizePagination(page, pageSize);

        var query = _db.Bookings
            .AsNoTracking()
            .Where(b => b.DoctorId == doctor.Id);

        if (status.HasValue)
        {
            query = query.Where(b => b.Status == status.Value);
        }

        if (date.HasValue)
        {
            query = query.Where(b => b.Date == date.Value);
        }

        var totalCount = await query.CountAsync(ct);

        // Upcoming confirmed appointments ordered soonest first; historical ordered newest first
        var ordered = status == BookingStatus.Confirmed
            ? query.OrderBy(b => b.Date).ThenBy(b => b.Slot)
            : query.OrderByDescending(b => b.Date).ThenByDescending(b => b.CreatedAt);

        var items = await ordered
            .Skip((normalizedPage - 1) * normalizedPageSize)
            .Take(normalizedPageSize)
            .Select(b => new BookingDto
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
            })
            .ToListAsync(ct);

        return PagedResult<BookingDto>.Create(items, normalizedPage, normalizedPageSize, totalCount);
    }

    public async Task<DoctorDashboardSummaryDto> GetDoctorSummaryAsync(
        string doctorUserId,
        CancellationToken ct = default)
    {
        var doctor = await RequireApprovedDoctorAsync(doctorUserId, ct);

        var grouped = await _db.Bookings
            .AsNoTracking()
            .Where(b => b.DoctorId == doctor.Id)
            .GroupBy(b => b.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync(ct);

        var upcoming = grouped.FirstOrDefault(x => x.Status == BookingStatus.Confirmed)?.Count ?? 0;
        var examined = grouped.FirstOrDefault(x => x.Status == BookingStatus.Examined)?.Count ?? 0;
        var cancelled = grouped.FirstOrDefault(x => x.Status == BookingStatus.Cancelled)?.Count ?? 0;

        return new DoctorDashboardSummaryDto
        {
            UpcomingCount = upcoming,
            ExaminedCount = examined,
            CancelledCount = cancelled,
            TotalCount = upcoming + examined + cancelled
        };
    }

    public async Task<BookingDto> GetBookingByIdAsync(
        string userId,
        string? role,
        string bookingId,
        CancellationToken ct = default)
    {
        var isParent = string.Equals(role, "Parent", StringComparison.OrdinalIgnoreCase);
        var isDoctor = string.Equals(role, "Doctor", StringComparison.OrdinalIgnoreCase);

        if (isParent)
        {
            await RequireActiveParentAsync(userId, ct);
        }
        else if (isDoctor)
        {
            await RequireApprovedDoctorAsync(userId, ct);
        }
        else
        {
            throw new ForbiddenException("You are not authorized to access bookings.");
        }

        var booking = await _db.Bookings
            .AsNoTracking()
            .Where(b => b.Id == bookingId)
            .Select(b => new BookingDto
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
            })
            .FirstOrDefaultAsync(ct)
            ?? throw new NotFoundException("Booking not found.");

        if ((isParent && booking.ParentId != userId) || (isDoctor && booking.DoctorId != userId))
        {
            throw new ForbiddenException("You do not have access to this booking.");
        }

        return booking;
    }

    public async Task<BookingDto> CancelBookingAsync(
        string parentUserId,
        string bookingId,
        CancellationToken ct = default)
    {
        var parent = await RequireActiveParentAsync(parentUserId, ct);

        var booking = await _db.Bookings
            .Include(b => b.Child)
            .Include(b => b.Parent)
            .Include(b => b.Doctor)
            .FirstOrDefaultAsync(b => b.Id == bookingId, ct)
            ?? throw new NotFoundException("Booking not found.");

        if (booking.ParentId != parent.Id)
        {
            throw new ForbiddenException("You can only cancel your own bookings.");
        }

        if (booking.Status != BookingStatus.Confirmed)
        {
            throw new ConflictException($"Only confirmed bookings can be cancelled (current status: {booking.Status}).");
        }

        var now = DateTimeOffset.UtcNow;
        booking.Status = BookingStatus.Cancelled;
        booking.CancelledAt = now;
        booking.UpdatedAt = now;

        await _db.SaveChangesAsync(ct);

        return MapToDto(booking);
    }

    public async Task<BookingDto> MarkExaminedAsync(
        string doctorUserId,
        string bookingId,
        CancellationToken ct = default)
    {
        var doctor = await RequireApprovedDoctorAsync(doctorUserId, ct);

        var booking = await _db.Bookings
            .Include(b => b.Child)
            .Include(b => b.Parent)
            .Include(b => b.Doctor)
            .FirstOrDefaultAsync(b => b.Id == bookingId, ct)
            ?? throw new NotFoundException("Booking not found.");

        if (booking.DoctorId != doctor.Id)
        {
            throw new ForbiddenException("You can only update bookings assigned to you.");
        }

        if (booking.Status != BookingStatus.Confirmed)
        {
            throw new ConflictException($"Only confirmed bookings can be marked as examined (current status: {booking.Status}).");
        }

        booking.Status = BookingStatus.Examined;
        booking.UpdatedAt = DateTimeOffset.UtcNow;

        await _db.SaveChangesAsync(ct);

        return MapToDto(booking);
    }

    private static BookingDto MapToDto(Booking b) => new()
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

    private async Task<Parent> RequireActiveParentAsync(string parentUserId, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(parentUserId))
        {
            throw new UnauthorizedAccessException("User is not authenticated.");
        }

        var parent = await _db.Parents
            .FirstOrDefaultAsync(p => p.Id == parentUserId, ct)
            ?? throw new ForbiddenException("Only parents can perform this action.");

        if (!parent.IsActive)
        {
            throw new ForbiddenException("This parent account is inactive.");
        }

        return parent;
    }

    private async Task<Doctor> RequireApprovedDoctorAsync(string doctorUserId, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(doctorUserId))
        {
            throw new UnauthorizedAccessException("User is not authenticated.");
        }

        var doctor = await _db.Doctors
            .FirstOrDefaultAsync(d => d.Id == doctorUserId, ct)
            ?? throw new ForbiddenException("Only verified doctors can perform this action.");

        if (!doctor.IsActive)
        {
            throw new ForbiddenException("This doctor account is inactive.");
        }

        if (doctor.VerificationStatus != VerificationStatus.Approved)
        {
            throw new ForbiddenException("Only verified doctors can access bookings.");
        }

        return doctor;
    }
}
