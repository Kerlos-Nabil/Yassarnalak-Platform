





using Microsoft.EntityFrameworkCore;
using Yassarnalak.Application.DTOs;
using Yassarnalak.Application.Interfaces;
using Yassarnalak.Domain.Entities;

namespace Yassarnalak.Infrastructure.Repositories;

public class ProfessionalRepository : IProfessionalRepository
{
    private readonly IApplicationDbContext _context;

    public ProfessionalRepository(IApplicationDbContext context)
    {
        _context = context;
    }

    // Endpoint 14: List Professionals
    public async Task<PaginationResponseDto<ProfessionalDto>>
        GetProfessionalsAsync(ProfessionalQueryDto query)
    {
        var page = query.Page < 1 ? 1 : query.Page;
        var pageSize = query.PageSize < 1 ? 12 : Math.Min(query.PageSize, 50);

        var doctors = await _context.Doctors.AsNoTracking()
            .Where(d => d.VerificationStatus == "approved")
            .Select(d => new ProfessionalDto
            {
                Id = d.Id,
                Kind = "doctor",
                Name = d.FullName,
                Specialty = d.Specialty,
                Governorate = d.Governorate,
                Area = d.Area,
                ClinicName = d.ClinicName,
                ExperienceYears = d.ExperienceYears,
                AvgRating = d.AvgRating,
                ReviewCount = d.ReviewCount,
                Price = d.Price
            }).ToListAsync();

        var specialists = await _context.Specialists.AsNoTracking()
            .Where(s => s.VerificationStatus == "approved")
            .Select(s => new ProfessionalDto
            {
                Id = s.Id,
                Kind = "specialist",
                Name = s.FullName,
                Specialty = s.Specialty,
                Governorate = s.Governorate,
                Area = s.Area,
                ExperienceYears = s.ExperienceYears,
                AvgRating = s.AvgRating,
                ReviewCount = s.ReviewCount
            }).ToListAsync();

        var professionals = doctors.Concat(specialists).AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Kind))
            professionals = professionals.Where(p => p.Kind == query.Kind.ToLower());

        if (!string.IsNullOrWhiteSpace(query.Governorate))
            professionals = professionals.Where(p => p.Governorate == query.Governorate);

        if (!string.IsNullOrWhiteSpace(query.Area))
            professionals = professionals.Where(p => p.Area == query.Area);

        if (!string.IsNullOrWhiteSpace(query.Specialty))
            professionals = professionals.Where(p => p.Specialty == query.Specialty);

        if (!string.IsNullOrWhiteSpace(query.Search))
            professionals = professionals.Where(p =>
                p.Name.Contains(query.Search) ||
                (p.ClinicName != null && p.ClinicName.Contains(query.Search)));

        var results = professionals.ToList();
        var totalCount = results.Count;
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
        var items = results.Skip((page - 1) * pageSize).Take(pageSize).ToList();

        return new PaginationResponseDto<ProfessionalDto>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = totalPages
        };
    }

    // Endpoint 15: Professional Profile
    public async Task<ProfessionalProfileDto?> GetProfessionalByIdAsync(string id)
    {
        var doctor = await _context.Doctors.AsNoTracking()
            .Where(d => d.Id == id && d.VerificationStatus == "approved")
            .Select(d => new ProfessionalProfileDto
            {
                Id = d.Id,
                Kind = "doctor",
                Name = d.FullName,
                Specialty = d.Specialty,
                Governorate = d.Governorate,
                Area = d.Area,
                ClinicName = d.ClinicName,
                ExperienceYears = d.ExperienceYears,
                AvgRating = d.AvgRating,
                ReviewCount = d.ReviewCount,
                Price = d.Price,
                Bio = d.Bio,
                ClinicAddress = d.ClinicAddress,
                Qualifications = d.Qualifications.Select(q => q.Title).ToList()
            }).FirstOrDefaultAsync();

        if (doctor != null)
            return doctor;

        var specialist = await _context.Specialists.AsNoTracking()
            .Where(s => s.Id == id && s.VerificationStatus == "approved")
            .Select(s => new ProfessionalProfileDto
            {
                Id = s.Id,
                Kind = "specialist",
                Name = s.FullName,
                Specialty = s.Specialty,
                Governorate = s.Governorate,
                Area = s.Area,
                ExperienceYears = s.ExperienceYears,
                AvgRating = s.AvgRating,
                ReviewCount = s.ReviewCount,
                Bio = s.Bio,
                Qualifications = s.Qualifications.Select(q => q.Title).ToList()
            }).FirstOrDefaultAsync();

        return specialist;
    }

    // Endpoint 16: Update My Profile
    public async Task<bool> UpdateProfessionalAsync(
        string professionalId,
        UpdateProfessionalDto dto)
    {
        var professional = await _context.Doctors
            .Include(d => d.Qualifications)
            .FirstOrDefaultAsync(d => d.Id == professionalId);

        if (professional == null)
        {
            var specialist = await _context.Specialists
                .Include(s => s.Qualifications)
                .FirstOrDefaultAsync(s => s.Id == professionalId);

            if (specialist == null)
                return false;

            UpdateSharedFields(specialist, dto);
            UpdateQualifications(specialist.Qualifications, dto.Qualifications);
        }
        else
        {
            UpdateSharedFields(professional, dto);

            if (dto.ClinicName != null)
                professional.ClinicName = dto.ClinicName;

            if (dto.ClinicAddress != null)
                professional.ClinicAddress = dto.ClinicAddress;

            if (dto.Price.HasValue)
                professional.Price = dto.Price;

            UpdateQualifications(professional.Qualifications, dto.Qualifications);
        }

        await _context.SaveChangesAsync();
        return true;
    }

    private static void UpdateSharedFields(
        Professional professional,
        UpdateProfessionalDto dto)
    {
        if (dto.Bio != null)
            professional.Bio = dto.Bio;

        if (dto.ExperienceYears.HasValue)
            professional.ExperienceYears = dto.ExperienceYears;

        if (!string.IsNullOrWhiteSpace(dto.Specialty))
            professional.Specialty = dto.Specialty;
    }

    private static void UpdateQualifications(
        ICollection<Qualification> existingQualifications,
        List<string>? newQualifications)
    {
        if (newQualifications == null)
            return;

        existingQualifications.Clear();

        foreach (var title in newQualifications.Where(q => !string.IsNullOrWhiteSpace(q)))
        {
            existingQualifications.Add(new Qualification
            {
                Title = title.Trim()
            });
        }
    }

    // Endpoint 17: Get Professional Availability
    public async Task<List<AvailabilityDayDto>> GetProfessionalAvailabilityAsync(
        string professionalId,
        int days)
    {
        if (days < 1)
            days = 1;

        if (days > 30)
            days = 30;

        var startDate = DateOnly.FromDateTime(DateTime.Today);
        var endDate = startDate.AddDays(days);

        var professionalExists =
            await _context.Doctors.AnyAsync(d => d.Id == professionalId) ||
            await _context.Specialists.AnyAsync(s => s.Id == professionalId);

        if (!professionalExists)
            return new List<AvailabilityDayDto>();

        var availabilities = await _context.ProfessionalAvailabilities
            .AsNoTracking()
            .Where(a => a.ProfessionalId == professionalId)
            .ToListAsync();

        var appointments = await _context.Appointments
            .AsNoTracking()
            .Where(a =>
                a.ProfessionalId == professionalId &&
                a.AppointmentDate >= startDate.ToDateTime(TimeOnly.MinValue) &&
                a.AppointmentDate < endDate.ToDateTime(TimeOnly.MinValue) &&
                (a.Status == "Pending" || a.Status == "Confirmed"))
            .ToListAsync();

        var result = new List<AvailabilityDayDto>();

        for (int i = 0; i < days; i++)
        {
            var currentDate = startDate.AddDays(i);

            var dayAvailability = availabilities
                .Where(a => a.DayOfWeek == (int)currentDate.DayOfWeek)
                .ToList();

            var dayDto = new AvailabilityDayDto
            {
                Date = currentDate
            };

            foreach (var availability in dayAvailability)
            {
                if (availability.SlotDurationMinutes <= 0 ||
                    availability.EndTime <= availability.StartTime)
                    continue;

                var currentTime = availability.StartTime;

                while (currentTime.AddMinutes(
                    availability.SlotDurationMinutes) <= availability.EndTime)
                {
                    var slotTime = currentTime;

                    var isTaken = appointments.Any(a =>
                        DateOnly.FromDateTime(a.AppointmentDate) == currentDate &&
                        a.AppointmentTime == slotTime);

                    var formattedTime = slotTime.ToString("h:mm") +
                        (slotTime.Hour < 12 ? " ص" : " م");

                    if (!dayDto.Slots.Any(s => s.Time == formattedTime))
                    {
                        dayDto.Slots.Add(new AvailabilitySlotDto
                        {
                            Time = formattedTime,
                            Taken = isTaken
                        });
                    }

                    currentTime = currentTime.AddMinutes(
                        availability.SlotDurationMinutes);
                }
            }

            result.Add(dayDto);
        }

        return result;
    }

    // Endpoint 21: Get My Linked Children
    public async Task<List<LinkedChildDto>> GetMyChildrenAsync(string professionalId)
    {
        var links = await _context.ChildProfessionalLinks
            .AsNoTracking()
            .Include(link => link.Child)
            .Where(link =>
                link.ProfessionalId == professionalId &&
                link.Status == "active")
            .OrderByDescending(link => link.CreatedAt)
            .ToListAsync();

        var result = links.Select(link => new LinkedChildDto
        {
            ChildId = link.ChildId,
            Name = string.IsNullOrWhiteSpace(link.Child.Nickname)
                ? link.Child.FullName
                : link.Child.Nickname!,
            AgeText = CalculateAgeText(link.Child.BirthDate),
            LearningDifficulty = null,
            LinkedSince = link.CreatedAt,
            LastActivityAt = null
        }).ToList();

        return result;
    }

    private static string CalculateAgeText(DateOnly birthDate)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);

        var age = today.Year - birthDate.Year;

        if (birthDate > today.AddYears(-age))
            age--;

        if (age < 0)
            age = 0;

        var arabicAge = age.ToString()
            .Replace("0", "٠")
            .Replace("1", "١")
            .Replace("2", "٢")
            .Replace("3", "٣")
            .Replace("4", "٤")
            .Replace("5", "٥")
            .Replace("6", "٦")
            .Replace("7", "٧")
            .Replace("8", "٨")
            .Replace("9", "٩");

        return $"{arabicAge} سنوات";
    }
}
