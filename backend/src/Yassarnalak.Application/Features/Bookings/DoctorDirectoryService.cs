using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Yassarnalak.Application.Common.Models;
using Yassarnalak.Application.Features.Bookings.DTOs;
using Yassarnalak.Application.Features.Bookings.Validators;
using Yassarnalak.Application.Interfaces;
using Yassarnalak.Domain.Entities;
using Yassarnalak.Domain.Enums;
using Yassarnalak.Domain.Exceptions;

namespace Yassarnalak.Application.Features.Bookings;

public class DoctorDirectoryService : IDoctorDirectoryService
{
    private readonly IApplicationDbContext _db;

    public DoctorDirectoryService(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<PagedResult<DoctorSummaryDto>> GetApprovedDoctorsAsync(
        string? governorate = null,
        string? area = null,
        string? specialty = null,
        string? search = null,
        string? sort = null,
        int page = 1,
        int pageSize = 12,
        CancellationToken ct = default)
    {
        var (normalizedPage, normalizedPageSize) = BookingInputValidator.NormalizePagination(page, pageSize);

        var query = _db.Doctors
            .AsNoTracking()
            .Where(d => d.IsActive && d.VerificationStatus == VerificationStatus.Approved);

        if (!string.IsNullOrWhiteSpace(governorate))
        {
            var gov = governorate.Trim();
            query = query.Where(d => d.Governorate == gov);
        }

        if (!string.IsNullOrWhiteSpace(area))
        {
            var ar = area.Trim();
            query = query.Where(d => d.Area == ar);
        }

        if (!string.IsNullOrWhiteSpace(specialty))
        {
            var spec = specialty.Trim();
            query = query.Where(d => d.Specialty == spec);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(d =>
                d.FullName.Contains(term) ||
                (d.ClinicName != null && d.ClinicName.Contains(term)) ||
                d.Specialty.Contains(term));
        }

        var totalCount = await query.CountAsync(ct);

        query = sort?.Trim().ToLowerInvariant() switch
        {
            "price" => query.OrderBy(d => d.Price).ThenByDescending(d => d.AvgRating).ThenBy(d => d.FullName),
            "rating" => query.OrderByDescending(d => d.AvgRating).ThenBy(d => d.FullName),
            _ => query.OrderByDescending(d => d.AvgRating).ThenBy(d => d.Price).ThenBy(d => d.FullName)
        };

        var doctors = await query
            .Skip((normalizedPage - 1) * normalizedPageSize)
            .Take(normalizedPageSize)
            .ToListAsync(ct);

        var doctorIds = doctors.Select(d => d.Id).ToList();
        var start = DoctorScheduleHelper.EgyptToday().AddDays(1);
        var end = start.AddDays(30);

        var activeBookings = doctorIds.Count == 0
            ? new List<(string DoctorId, DateOnly Date, string Slot)>()
            : (await _db.Bookings
                .AsNoTracking()
                .Where(b => doctorIds.Contains(b.DoctorId)
                    && b.Status != BookingStatus.Cancelled
                    && b.Date >= start
                    && b.Date <= end)
                .Select(b => new { b.DoctorId, b.Date, b.Slot })
                .ToListAsync(ct))
                .Select(b => (b.DoctorId, b.Date, b.Slot))
                .ToList();

        var takenLookup = activeBookings
            .GroupBy(b => b.DoctorId)
            .ToDictionary(
                g => g.Key,
                g => (IReadOnlySet<(DateOnly, string)>)g.Select(x => (x.Date, x.Slot)).ToHashSet());

        var items = doctors.Select(d =>
        {
            var workDays = DoctorScheduleHelper.ParseWorkDays(d.WorkDaysJson);
            var slots = DoctorScheduleHelper.ParseSlots(d.SlotsJson);
            var taken = takenLookup.TryGetValue(d.Id, out var set)
                ? set
                : new HashSet<(DateOnly, string)>();

            return new DoctorSummaryDto
            {
                Id = d.Id,
                Name = d.FullName,
                Specialty = d.Specialty,
                Governorate = d.Governorate,
                Area = d.Area,
                ClinicName = d.ClinicName,
                ClinicAddress = d.ClinicAddress,
                Price = d.Price,
                ExperienceYears = d.ExperienceYears,
                AvgRating = d.AvgRating,
                WorkDays = workDays,
                Slots = slots,
                NextFreeSlot = DoctorScheduleHelper.FindNextFreeSlot(workDays, slots, taken)
            };
        }).ToList();

        return PagedResult<DoctorSummaryDto>.Create(items, normalizedPage, normalizedPageSize, totalCount);
    }

    public async Task<DoctorDetailDto> GetApprovedDoctorByIdAsync(string doctorId, CancellationToken ct = default)
    {
        var doctor = await _db.Doctors
            .AsNoTracking()
            .FirstOrDefaultAsync(d =>
                d.Id == doctorId &&
                d.IsActive &&
                d.VerificationStatus == VerificationStatus.Approved, ct)
            ?? throw new NotFoundException("Doctor not found.");

        return await MapDetailAsync(doctor, ct);
    }

    public async Task<List<DoctorAvailabilityDayDto>> GetDoctorAvailabilityAsync(
        string doctorId,
        int days = 6,
        CancellationToken ct = default)
    {
        var doctor = await _db.Doctors
            .AsNoTracking()
            .FirstOrDefaultAsync(d =>
                d.Id == doctorId &&
                d.IsActive &&
                d.VerificationStatus == VerificationStatus.Approved, ct)
            ?? throw new NotFoundException("Doctor not found.");

        var clampedDays = Math.Clamp(days, 1, 14);
        var workDays = DoctorScheduleHelper.ParseWorkDays(doctor.WorkDaysJson);
        var slots = DoctorScheduleHelper.ParseSlots(doctor.SlotsJson);

        var start = DoctorScheduleHelper.EgyptToday().AddDays(1);
        var end = start.AddDays(30);

        var takenList = await _db.Bookings
            .AsNoTracking()
            .Where(b => b.DoctorId == doctor.Id
                && b.Status != BookingStatus.Cancelled
                && b.Date >= start
                && b.Date <= end)
            .Select(b => new { b.Date, b.Slot })
            .ToListAsync(ct);

        var takenSet = takenList.Select(x => (x.Date, x.Slot)).ToHashSet();

        return DoctorScheduleHelper.BuildAvailability(workDays, slots, takenSet, clampedDays);
    }

    public async Task<DoctorDetailDto> GetMyScheduleAsync(string doctorUserId, CancellationToken ct = default)
    {
        var doctor = await RequireApprovedDoctorAsync(doctorUserId, ct);
        return await MapDetailAsync(doctor, ct);
    }

    public async Task<DoctorDetailDto> UpdateMyScheduleAsync(
        string doctorUserId,
        UpdateDoctorScheduleRequestDto dto,
        CancellationToken ct = default)
    {
        var doctor = await RequireApprovedDoctorAsync(doctorUserId, ct);
        var (workDays, slots, price, clinicName, clinicAddress, bio) =
            BookingInputValidator.ValidateScheduleUpdate(dto);

        doctor.WorkDaysJson = JsonSerializer.Serialize(workDays);
        doctor.SlotsJson = JsonSerializer.Serialize(slots);
        doctor.Price = price;

        if (clinicName is not null)
        {
            doctor.ClinicName = clinicName;
        }

        if (clinicAddress is not null)
        {
            doctor.ClinicAddress = clinicAddress;
        }

        if (bio is not null)
        {
            doctor.Bio = bio;
        }

        await _db.SaveChangesAsync(ct);
        return await MapDetailAsync(doctor, ct);
    }

    private async Task<Doctor> RequireApprovedDoctorAsync(string doctorUserId, CancellationToken ct)
    {
        var doctor = await _db.Doctors
            .FirstOrDefaultAsync(d => d.Id == doctorUserId, ct)
            ?? throw new ForbiddenException("Only verified doctors can manage clinic schedules.");

        if (!doctor.IsActive)
        {
            throw new ForbiddenException("Doctor account is inactive.");
        }

        if (doctor.VerificationStatus != VerificationStatus.Approved)
        {
            throw new ForbiddenException("Only verified doctors can access this feature.");
        }

        return doctor;
    }

    private async Task<DoctorDetailDto> MapDetailAsync(Doctor doctor, CancellationToken ct)
    {
        var workDays = DoctorScheduleHelper.ParseWorkDays(doctor.WorkDaysJson);
        var slots = DoctorScheduleHelper.ParseSlots(doctor.SlotsJson);

        var start = DoctorScheduleHelper.EgyptToday().AddDays(1);
        var end = start.AddDays(30);

        var takenList = await _db.Bookings
            .AsNoTracking()
            .Where(b => b.DoctorId == doctor.Id
                && b.Status != BookingStatus.Cancelled
                && b.Date >= start
                && b.Date <= end)
            .Select(b => new { b.Date, b.Slot })
            .ToListAsync(ct);

        var takenSet = takenList.Select(x => (x.Date, x.Slot)).ToHashSet();

        return new DoctorDetailDto
        {
            Id = doctor.Id,
            Name = doctor.FullName,
            Specialty = doctor.Specialty,
            Governorate = doctor.Governorate,
            Area = doctor.Area,
            ClinicName = doctor.ClinicName,
            ClinicAddress = doctor.ClinicAddress,
            Price = doctor.Price,
            ExperienceYears = doctor.ExperienceYears,
            AvgRating = doctor.AvgRating,
            WorkDays = workDays,
            Slots = slots,
            NextFreeSlot = DoctorScheduleHelper.FindNextFreeSlot(workDays, slots, takenSet),
            Bio = doctor.Bio,
            Workplace = doctor.Workplace,
            LicenseNo = doctor.LicenseNo,
            PhoneNumber = doctor.PhoneNumber
        };
    }
}
