using Yassarnalak.Domain.Entities;

namespace Yassarnalak.Application.Interfaces;

public interface IDoctorRepository
{
    Task AddAsync(Doctor doctor);

    Task<Doctor?> GetByIdAsync(string doctorId, bool asNoTracking = false, CancellationToken cancellationToken = default);

    Task<Doctor?> GetApprovedByIdAsync(string doctorId, CancellationToken cancellationToken = default);

    Task<(List<Doctor> Items, int TotalCount)> GetApprovedPageAsync(
        string? governorate,
        string? area,
        string? specialty,
        string? search,
        string? sort,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);
}
