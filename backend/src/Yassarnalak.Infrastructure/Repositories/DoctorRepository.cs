using Microsoft.EntityFrameworkCore;
using Yassarnalak.Application.Interfaces;
using Yassarnalak.Domain.Entities;
using Yassarnalak.Domain.Enums;
using Yassarnalak.Infrastructure.Persistence.Context;

namespace Yassarnalak.Infrastructure.Repositories;

public class DoctorRepository : IDoctorRepository
{
    private readonly ApplicationDbContext _context;

    public DoctorRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Doctor doctor)
    {
        await _context.Doctors.AddAsync(doctor);
        await _context.SaveChangesAsync();
    }

    public Task<Doctor?> GetByIdAsync(
        string doctorId,
        bool asNoTracking = false,
        CancellationToken cancellationToken = default)
    {
        var query = asNoTracking ? _context.Doctors.AsNoTracking() : _context.Doctors;
        return query.FirstOrDefaultAsync(d => d.Id == doctorId, cancellationToken);
    }

    public Task<Doctor?> GetApprovedByIdAsync(string doctorId, CancellationToken cancellationToken = default) =>
        _context.Doctors
            .AsNoTracking()
            .FirstOrDefaultAsync(d =>
                d.Id == doctorId &&
                d.IsActive &&
                d.VerificationStatus == VerificationStatus.Approved, cancellationToken);

    public async Task<(List<Doctor> Items, int TotalCount)> GetApprovedPageAsync(
        string? governorate,
        string? area,
        string? specialty,
        string? search,
        string? sort,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Doctors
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

        var totalCount = await query.CountAsync(cancellationToken);

        query = sort?.Trim().ToLowerInvariant() switch
        {
            "price" => query.OrderBy(d => d.Price).ThenByDescending(d => d.AvgRating).ThenBy(d => d.FullName),
            "rating" => query.OrderByDescending(d => d.AvgRating).ThenBy(d => d.FullName),
            _ => query.OrderByDescending(d => d.AvgRating).ThenBy(d => d.Price).ThenBy(d => d.FullName)
        };

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }
}
