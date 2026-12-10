using System.Text.Json;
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
    private readonly IDoctorRepository _doctors;
    private readonly IBookingRepository _bookings;
    private readonly IUnitOfWork _unitOfWork;

    public DoctorDirectoryService(
        IDoctorRepository doctors,
        IBookingRepository bookings,
        IUnitOfWork unitOfWork)
    {
        _doctors = doctors;
        _bookings = bookings;
        _unitOfWork = unitOfWork;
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
        var (normalizedPage, normalizedPageSize) = PaginationDefaults.Normalize(page, pageSize);

        var (doctors, totalCount) = await _doctors.GetApprovedPageAsync(
            governorate, area, specialty, search, sort, normalizedPage, normalizedPageSize, ct);

        var doctorIds = doctors.Select(d => d.Id).ToList();
        var start = DoctorScheduleHelper.EgyptToday().AddDays(1);
        var end = start.AddDays(30);

        var activeBookings = await _bookings.GetTakenSlotsForDoctorsAsync(doctorIds, start, end, ct);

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
        var doctor = await _doctors.GetApprovedByIdAsync(doctorId, ct)
            ?? throw new NotFoundException("Doctor not found.");

        return await MapDetailAsync(doctor, ct);
    }

    public async Task<List<DoctorAvailabilityDayDto>> GetDoctorAvailabilityAsync(
        string doctorId,
        int days = 6,
        CancellationToken ct = default)
    {
        var doctor = await _doctors.GetApprovedByIdAsync(doctorId, ct)
            ?? throw new NotFoundException("Doctor not found.");

        var clampedDays = Math.Clamp(days, 1, 14);
        var workDays = DoctorScheduleHelper.ParseWorkDays(doctor.WorkDaysJson);
        var slots = DoctorScheduleHelper.ParseSlots(doctor.SlotsJson);

        var start = DoctorScheduleHelper.EgyptToday().AddDays(1);
        var end = start.AddDays(30);

        var takenList = await _bookings.GetTakenSlotsForDoctorAsync(doctor.Id, start, end, ct);
        var takenSet = takenList.ToHashSet();

        return DoctorScheduleHelper.BuildAvailability(workDays, slots, takenSet, clampedDays);
    }

    public async Task<DoctorDetailDto> GetMyScheduleAsync(string doctorUserId, CancellationToken ct = default)
    {
        var doctor = await RequireApprovedDoctorAsync(doctorUserId, asNoTracking: true, ct);
        return await MapDetailAsync(doctor, ct);
    }

    public async Task<DoctorDetailDto> UpdateMyScheduleAsync(
        string doctorUserId,
        UpdateDoctorScheduleRequestDto dto,
        CancellationToken ct = default)
    {
        var doctor = await RequireApprovedDoctorAsync(doctorUserId, asNoTracking: false, ct);
        var (workDays, slots, price, experienceYears, clinicName, clinicAddress, bio) =
            BookingInputValidator.ValidateScheduleUpdate(dto);

        doctor.WorkDaysJson = JsonSerializer.Serialize(workDays);
        doctor.SlotsJson = JsonSerializer.Serialize(slots);
        doctor.Price = price;
        if (dto.ExperienceYears.HasValue)
        {
            doctor.ExperienceYears = experienceYears;
        }
        doctor.ClinicName = clinicName;
        doctor.Workplace = clinicName;
        doctor.ClinicAddress = clinicAddress;
        doctor.Bio = bio;

        await _unitOfWork.SaveChangesAsync(ct);
        return await MapDetailAsync(doctor, ct);
    }

    private async Task<Doctor> RequireApprovedDoctorAsync(string doctorUserId, bool asNoTracking, CancellationToken ct)
    {
        var doctor = await _doctors.GetByIdAsync(doctorUserId, asNoTracking, ct)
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

        var takenList = await _bookings.GetTakenSlotsForDoctorAsync(doctor.Id, start, end, ct);
        var takenSet = takenList.ToHashSet();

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
