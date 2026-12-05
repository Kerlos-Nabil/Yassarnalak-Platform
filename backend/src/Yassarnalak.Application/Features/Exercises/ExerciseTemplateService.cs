using Microsoft.EntityFrameworkCore;
using Yassarnalak.Application.Features.Exercises.DTOs;
using Yassarnalak.Application.Interfaces;

namespace Yassarnalak.Application.Features.Exercises;

public class ExerciseTemplateService : IExerciseTemplateService
{
    private readonly IApplicationDbContext _db;

    public ExerciseTemplateService(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<List<ExerciseTemplateDto>> GetAllAsync(CancellationToken ct = default)
    {
        // Few rows, so we load entities and map in memory (simpler than projecting JSON columns in SQL).
        var templates = await _db.ExerciseTemplates
            .AsNoTracking()
            .OrderBy(t => t.Id)
            .ToListAsync(ct);

        return templates.Select(t => t.ToDto()).ToList();
    }

    public async Task<ExerciseTemplateDto> GetByIdAsync(string id, CancellationToken ct = default)
    {
        var template = await _db.ExerciseTemplates
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id, ct)
            ?? throw new KeyNotFoundException($"Template '{id}' was not found.");

        return template.ToDto();
    }
}
