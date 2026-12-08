using Microsoft.EntityFrameworkCore;
using Yassarnalak.Application.Interfaces;
using Yassarnalak.Domain.Entities;
using Yassarnalak.Infrastructure.Persistence.Context;

namespace Yassarnalak.Infrastructure.Repositories;

public class ExerciseTemplateRepository : IExerciseTemplateRepository
{
    private readonly ApplicationDbContext _context;

    public ExerciseTemplateRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public Task<List<ExerciseTemplate>> GetAllOrderedAsync(CancellationToken cancellationToken = default) =>
        _context.ExerciseTemplates
            .AsNoTracking()
            .OrderBy(t => t.Id)
            .ToListAsync(cancellationToken);

    public Task<ExerciseTemplate?> GetByIdReadOnlyAsync(string id, CancellationToken cancellationToken = default) =>
        _context.ExerciseTemplates
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
}
