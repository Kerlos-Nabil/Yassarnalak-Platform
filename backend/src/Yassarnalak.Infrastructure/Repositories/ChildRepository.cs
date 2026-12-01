
using Microsoft.EntityFrameworkCore;
using Yassarnalak.Application.DTOs;
using Yassarnalak.Application.Interfaces;
using Yassarnalak.Domain.Entities;

namespace Yassarnalak.Infrastructure.Repositories;

public class ChildRepository : IChildRepository
{
    private readonly IApplicationDbContext _context;

    public ChildRepository(IApplicationDbContext context)
    {
        _context = context;
    }

    // Endpoint 18: Link a Professional
    public async Task<ChildProfessionalLinkDto?> CreateProfessionalLinkAsync(
        string childId,
        string parentId,
        CreateChildProfessionalLinkDto dto)
    {
        var child = await _context.Children
            .FirstOrDefaultAsync(c =>
                c.Id == childId &&
                c.ParentId == parentId);

        if (child == null)
            return null;

        var doctor = await _context.Doctors
            .FirstOrDefaultAsync(d =>
                d.Id == dto.ProfessionalId &&
                d.VerificationStatus == "approved");

        var specialist = doctor == null
            ? await _context.Specialists.FirstOrDefaultAsync(s =>
                s.Id == dto.ProfessionalId &&
                s.VerificationStatus == "approved")
            : null;

        var professional = (Professional?)doctor ?? specialist;

        if (professional == null)
            throw new ArgumentException("Professional not found or not approved.");

        var existingLink = await _context.ChildProfessionalLinks
            .AnyAsync(l =>
                l.ChildId == childId &&
                l.ProfessionalId == dto.ProfessionalId &&
                l.Status == "active");

        if (existingLink)
            throw new InvalidOperationException(
                "An active link already exists.");

        var link = new ChildProfessionalLink
        {
            ChildId = childId,
            ProfessionalId = dto.ProfessionalId,
            Status = "active",
            CreatedAt = DateTimeOffset.UtcNow
        };

        _context.ChildProfessionalLinks.Add(link);

        await _context.SaveChangesAsync();

        return new ChildProfessionalLinkDto
        {
            Id = link.Id,
            ChildId = link.ChildId,
            ProfessionalId = link.ProfessionalId,
            ProfessionalName = professional.FullName,
            Kind = doctor != null ? "doctor" : "specialist",
            Status = link.Status,
            CreatedAt = link.CreatedAt,
            EndedAt = link.EndedAt
        };
    }

    // Endpoint 19: List Links of a Child
    public async Task<List<ChildProfessionalLinkDto>> GetChildLinksAsync(
        string childId,
        string parentId)
    {
        var childExists = await _context.Children
            .AnyAsync(c =>
                c.Id == childId &&
                c.ParentId == parentId);

        if (!childExists)
            return new List<ChildProfessionalLinkDto>();

        var links = await _context.ChildProfessionalLinks
            .AsNoTracking()
            .Include(l => l.Professional)
            .Where(l => l.ChildId == childId)
            .OrderByDescending(l => l.CreatedAt)
            .ToListAsync();

        return links.Select(l => new ChildProfessionalLinkDto
        {
            Id = l.Id,
            ChildId = l.ChildId,
            ProfessionalId = l.ProfessionalId,
            ProfessionalName = l.Professional.FullName,
            Kind = l.Professional is Doctor ? "doctor" : "specialist",
            Status = l.Status,
            CreatedAt = l.CreatedAt,
            EndedAt = l.EndedAt
        }).ToList();
    }

    // Endpoint 20: End a Link
    public async Task<bool> EndProfessionalLinkAsync(
        string childId,
        string linkId,
        string parentId)
    {
        var link = await _context.ChildProfessionalLinks
            .FirstOrDefaultAsync(l =>
                l.Id == linkId &&
                l.ChildId == childId &&
                l.Child.ParentId == parentId &&
                l.Status == "active");

        if (link == null)
            return false;

        link.Status = "ended";
        link.EndedAt = DateTimeOffset.UtcNow;

        await _context.SaveChangesAsync();

        return true;
    }
}
