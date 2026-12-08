using Yassarnalak.Application.Features.Bookings.DTOs;
using Yassarnalak.Domain.Exceptions;

namespace Yassarnalak.Application.Features.Bookings.Validators;

public static class BookingInputValidator
{
    public static (string ChildId, string DoctorId, DateOnly Date, string Slot, string? Notes) ValidateCreateBooking(
        CreateBookingRequestDto? dto)
    {
        if (dto is null)
        {
            throw new ValidationException("Request body is required.");
        }

        var errors = new Dictionary<string, string[]>();

        var childId = (dto.ChildId ?? string.Empty).Trim();
        if (string.IsNullOrEmpty(childId))
        {
            errors["childId"] = ["ChildId is required."];
        }

        var doctorId = (dto.DoctorId ?? string.Empty).Trim();
        if (string.IsNullOrEmpty(doctorId))
        {
            errors["doctorId"] = ["DoctorId is required."];
        }

        var today = DoctorScheduleHelper.EgyptToday();
        if (dto.Date <= today)
        {
            errors["date"] = ["Booking date must be at least tomorrow."];
        }
        else if (dto.Date > today.AddDays(30))
        {
            errors["date"] = ["Booking date cannot be more than 30 days in advance."];
        }

        var slot = (dto.Slot ?? string.Empty).Trim();
        if (string.IsNullOrEmpty(slot) || slot.Length > 30)
        {
            errors["slot"] = ["Slot must be between 1 and 30 characters."];
        }

        var notes = string.IsNullOrWhiteSpace(dto.Notes) ? null : dto.Notes.Trim();
        if (notes is { Length: > 500 })
        {
            errors["notes"] = ["Notes cannot exceed 500 characters."];
        }

        if (errors.Count > 0)
        {
            throw new ValidationException("Booking validation failed.", errors);
        }

        return (childId, doctorId, dto.Date, slot, notes);
    }

    public static (List<int> WorkDays, List<string> Slots, decimal Price, string? ClinicName, string? ClinicAddress, string? Bio)
        ValidateScheduleUpdate(UpdateDoctorScheduleRequestDto? dto)
    {
        if (dto is null)
        {
            throw new ValidationException("Request body is required.");
        }

        var errors = new Dictionary<string, string[]>();

        var workDays = (dto.WorkDays ?? new List<int>())
            .Distinct()
            .OrderBy(d => d)
            .ToList();

        if (workDays.Any(d => d is < 0 or > 6))
        {
            errors["workDays"] = ["Work days must be integers between 0 (Sunday) and 6 (Saturday)."];
        }

        var slots = (dto.Slots ?? new List<string>())
            .Select(s => (s ?? string.Empty).Trim())
            .Where(s => !string.IsNullOrEmpty(s))
            .Distinct(StringComparer.Ordinal)
            .ToList();

        if (slots.Any(s => s.Length > 30))
        {
            errors["slots"] = ["Each slot label must be 30 characters or fewer."];
        }

        if (dto.Price is < 0 or > 100000)
        {
            errors["price"] = ["Price must be between 0 and 100000."];
        }

        var clinicName = string.IsNullOrWhiteSpace(dto.ClinicName) ? null : dto.ClinicName.Trim();
        if (clinicName is { Length: > 150 })
        {
            errors["clinicName"] = ["Clinic name cannot exceed 150 characters."];
        }

        var clinicAddress = string.IsNullOrWhiteSpace(dto.ClinicAddress) ? null : dto.ClinicAddress.Trim();
        if (clinicAddress is { Length: > 255 })
        {
            errors["clinicAddress"] = ["Clinic address cannot exceed 255 characters."];
        }

        var bio = string.IsNullOrWhiteSpace(dto.Bio) ? null : dto.Bio.Trim();
        if (bio is { Length: > 2000 })
        {
            errors["bio"] = ["Bio cannot exceed 2000 characters."];
        }

        if (errors.Count > 0)
        {
            throw new ValidationException("Schedule validation failed.", errors);
        }

        return (workDays, slots, dto.Price, clinicName, clinicAddress, bio);
    }

    public static (int Page, int PageSize) NormalizePagination(int page, int pageSize)
    {
        var normalizedPage = page < 1 ? 1 : page;
        var normalizedPageSize = pageSize < 1 ? 12 : Math.Min(pageSize, 50);
        return (normalizedPage, normalizedPageSize);
    }
}
