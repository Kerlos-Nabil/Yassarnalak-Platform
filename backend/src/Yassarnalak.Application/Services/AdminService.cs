using Microsoft.EntityFrameworkCore;
using Yassarnalak.Application.Common;
using Yassarnalak.Application.DTOs;
using Yassarnalak.Application.Interfaces;
using Yassarnalak.Domain.Enums;

namespace Yassarnalak.Application.Services;

public class AdminService : IAdminService
{
    private readonly IApplicationDbContext _context;

    public AdminService(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<ProfessionalSummaryDto>> GetProfessionalsAsync(
        string? status = "pending",
        int page = 1,
        int pageSize = 12,
        CancellationToken cancellationToken = default)
    {
        page = page < 1 ? 1 : page;
        pageSize = pageSize < 1 ? 12 : Math.Min(pageSize, 50);

        VerificationStatus? parsedStatus = null;
        if (!string.IsNullOrWhiteSpace(status) &&
            Enum.TryParse<VerificationStatus>(status.Trim(), ignoreCase: true, out var enumStatus))
        {
            parsedStatus = enumStatus;
        }

        var doctorsQuery = _context.Doctors.AsNoTracking();
        var specialistsQuery = _context.Specialists.AsNoTracking();

        if (parsedStatus.HasValue)
        {
            doctorsQuery = doctorsQuery.Where(d => d.VerificationStatus == parsedStatus.Value);
            specialistsQuery = specialistsQuery.Where(s => s.VerificationStatus == parsedStatus.Value);
        }

        var doctorItems = await doctorsQuery
            .Select(d => new ProfessionalSummaryDto
            {
                Id = d.Id,
                FullName = d.FullName,
                Email = d.Email ?? string.Empty,
                RoleOrType = "doctor",
                Specialty = d.Specialty,
                LicenseNo = d.LicenseNo ?? string.Empty,
                Workplace = d.Workplace ?? string.Empty,
                Documents = new List<ProfessionalDocumentDto>(),
                Status = d.VerificationStatus.ToString().ToLowerInvariant(),
                CreatedAt = d.CreatedAt,
                SubmittedAt = d.CreatedAt
            })
            .ToListAsync(cancellationToken);

        var specialistItems = await specialistsQuery
            .Select(s => new ProfessionalSummaryDto
            {
                Id = s.Id,
                FullName = s.FullName,
                Email = s.Email ?? string.Empty,
                RoleOrType = "specialist",
                Specialty = s.Specialization,
                LicenseNo = s.LicenseNo ?? string.Empty,
                Workplace = s.Workplace ?? string.Empty,
                Documents = new List<ProfessionalDocumentDto>(),
                Status = s.VerificationStatus.ToString().ToLowerInvariant(),
                CreatedAt = s.CreatedAt,
                SubmittedAt = s.CreatedAt
            })
            .ToListAsync(cancellationToken);

        var combined = doctorItems
            .Concat(specialistItems)
            .OrderByDescending(x => x.SubmittedAt)
            .ToList();

        var totalCount = combined.Count;
        var totalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)pageSize);

        var items = combined
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return new PagedResult<ProfessionalSummaryDto>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = totalPages
        };
    }




    public async Task ApproveProfessionalAsync(
string adminId,
string professionalId,
CancellationToken cancellationToken = default)
    {
        var doctor = await _context.Doctors
            .FirstOrDefaultAsync(d => d.Id == professionalId, cancellationToken);

        if (doctor is not null)
        {
            doctor.VerificationStatus = VerificationStatus.Approved;
            doctor.RejectionReason = null;
            doctor.ReviewedBy = adminId;
            doctor.ReviewedAt = DateTimeOffset.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);
            return;
        }

        var specialist = await _context.Specialists
            .FirstOrDefaultAsync(s => s.Id == professionalId, cancellationToken);

        if (specialist is not null)
        {
            specialist.VerificationStatus = VerificationStatus.Approved;
            specialist.RejectionReason = null;
            specialist.ReviewedBy = adminId;
            specialist.ReviewedAt = DateTimeOffset.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);
            return;
        }

        throw new KeyNotFoundException($"Professional with id '{professionalId}' was not found.");
    }

    public async Task RejectProfessionalAsync(
        string adminId,
        string professionalId,
        string reason,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(reason))
        {
            throw new ArgumentException("Rejection reason is required.", nameof(reason));
        }

        var doctor = await _context.Doctors
            .FirstOrDefaultAsync(d => d.Id == professionalId, cancellationToken);

        if (doctor is not null)
        {
            doctor.VerificationStatus = VerificationStatus.Rejected;
            doctor.RejectionReason = reason.Trim();
            doctor.ReviewedBy = adminId;
            doctor.ReviewedAt = DateTimeOffset.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);
            return;
        }

        var specialist = await _context.Specialists
            .FirstOrDefaultAsync(s => s.Id == professionalId, cancellationToken);

        if (specialist is not null)
        {
            specialist.VerificationStatus = VerificationStatus.Rejected;
            specialist.RejectionReason = reason.Trim();
            specialist.ReviewedBy = adminId;
            specialist.ReviewedAt = DateTimeOffset.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);
            return;
        }

        throw new KeyNotFoundException($"Professional with id '{professionalId}' was not found.");
    }


}