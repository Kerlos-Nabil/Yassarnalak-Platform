using System.ComponentModel.DataAnnotations;
using Yassarnalak.Domain.Enums;

namespace Yassarnalak.Application.Features.Bookings.DTOs;

public class DoctorSummaryDto
{
    public string Id { get; init; } = null!;

    public string Name { get; init; } = null!;

    public string Specialty { get; init; } = null!;

    public string? Governorate { get; init; }

    public string? Area { get; init; }

    public string? ClinicName { get; init; }

    public string? ClinicAddress { get; init; }

    public decimal Price { get; init; }

    public short? ExperienceYears { get; init; }

    public decimal? AvgRating { get; init; }

    public List<int> WorkDays { get; init; } = new();

    public List<string> Slots { get; init; } = new();

    public string? NextFreeSlot { get; init; }
}

public class DoctorDetailDto : DoctorSummaryDto
{
    public string? Bio { get; init; }

    public string? Workplace { get; init; }

    public string? LicenseNo { get; init; }

    public string? PhoneNumber { get; init; }
}

public class DoctorAvailabilitySlotDto
{
    public string Time { get; init; } = null!;

    public bool Taken { get; init; }
}

public class DoctorAvailabilityDayDto
{
    public string Date { get; init; } = null!;

    public List<DoctorAvailabilitySlotDto> Slots { get; init; } = new();
}

public class UpdateDoctorScheduleRequestDto
{
    [Required(ErrorMessage = "WorkDays is required.")]
    public List<int> WorkDays { get; set; } = new();

    [Required(ErrorMessage = "Slots is required.")]
    public List<string> Slots { get; set; } = new();

    [Range(0, 100000, ErrorMessage = "Price must be between 0 and 100000.")]
    public decimal Price { get; set; }

    [Range(0, 80, ErrorMessage = "ExperienceYears must be between 0 and 80.")]
    public short? ExperienceYears { get; set; }

    [MaxLength(150)]
    public string? ClinicName { get; set; }

    [MaxLength(255)]
    public string? ClinicAddress { get; set; }

    [MaxLength(2000)]
    public string? Bio { get; set; }
}

public class CreateBookingRequestDto
{
    [Required(ErrorMessage = "ChildId is required.")]
    public string ChildId { get; set; } = null!;

    [Required(ErrorMessage = "DoctorId is required.")]
    public string DoctorId { get; set; } = null!;

    [Required(ErrorMessage = "Date is required.")]
    public DateOnly Date { get; set; }

    [Required(ErrorMessage = "Slot is required.")]
    [StringLength(30, MinimumLength = 1)]
    public string Slot { get; set; } = null!;

    [MaxLength(500)]
    public string? Notes { get; set; }
}

public class BookingDto
{
    public string Id { get; init; } = null!;

    public string ChildId { get; init; } = null!;

    public string ChildName { get; init; } = null!;

    public DateOnly ChildBirthDate { get; init; }

    public string ParentId { get; init; } = null!;

    public string ParentName { get; init; } = null!;

    public string? ParentPhone { get; init; }

    public string DoctorId { get; init; } = null!;

    public string DoctorName { get; init; } = null!;

    public string DoctorSpecialty { get; init; } = null!;

    public string? ClinicName { get; init; }

    public string? ClinicAddress { get; init; }

    public decimal Price { get; init; }

    public string Date { get; init; } = null!;

    public string Slot { get; init; } = null!;

    public BookingStatus Status { get; init; }

    public string? Notes { get; init; }

    public DateTimeOffset CreatedAt { get; init; }

    public DateTimeOffset? CancelledAt { get; init; }
}

public class DoctorDashboardSummaryDto
{
    public int UpcomingCount { get; init; }

    public int ExaminedCount { get; init; }

    public int CancelledCount { get; init; }

    public int TotalCount { get; init; }
}
