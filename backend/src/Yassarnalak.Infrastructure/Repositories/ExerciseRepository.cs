using Microsoft.EntityFrameworkCore;
using Yassarnalak.Application.Features.Exercises.DTOs;
using Yassarnalak.Application.Interfaces;
using Yassarnalak.Domain.Entities;
using Yassarnalak.Domain.Enums;
using Yassarnalak.Infrastructure.Persistence.Context;

namespace Yassarnalak.Infrastructure.Repositories;

public class ExerciseRepository : IExerciseRepository
{
    private readonly ApplicationDbContext _context;

    public ExerciseRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public void Add(Exercise exercise) => _context.Exercises.Add(exercise);

    public Task<Exercise?> GetOwnedAsync(
        string specialistId,
        Guid id,
        bool asNoTracking = false,
        bool includeTemplate = false,
        CancellationToken cancellationToken = default)
    {
        IQueryable<Exercise> query = _context.Exercises;

        if (asNoTracking)
        {
            query = query.AsNoTracking();
        }

        if (includeTemplate)
        {
            query = query.Include(e => e.Template);
        }

        return query.FirstOrDefaultAsync(e => e.Id == id && e.SpecialistId == specialistId, cancellationToken);
    }

    public async Task<(List<ExerciseListItemDto> Items, int TotalCount)> ListMineAsync(
        string specialistId,
        ExerciseListQuery query,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var exercises = _context.Exercises
            .AsNoTracking()
            .Where(e => e.SpecialistId == specialistId);

        exercises = query.Status.HasValue
            ? exercises.Where(e => e.Status == query.Status.Value)
            : exercises.Where(e => e.Status != ExerciseStatus.Archived);

        if (!string.IsNullOrWhiteSpace(query.SkillArea))
        {
            var skillArea = query.SkillArea.Trim();
            exercises = exercises.Where(e => e.SkillArea == skillArea);
        }

        if (query.Level.HasValue)
        {
            exercises = exercises.Where(e => e.Level == query.Level.Value);
        }

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim();
            exercises = exercises.Where(e => e.Title.Contains(term));
        }

        var totalCount = await exercises.CountAsync(cancellationToken);

        var items = await exercises
            .OrderByDescending(e => e.UpdatedAt)
            .ThenByDescending(e => e.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(e => new ExerciseListItemDto
            {
                Id = e.Id,
                Title = e.Title,
                TemplateId = e.TemplateId,
                SkillArea = e.SkillArea,
                Level = e.Level,
                Status = e.Status,
                UpdatedAt = e.UpdatedAt
            })
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task RemoveAsync(Exercise exercise, CancellationToken cancellationToken = default)
    {
        var assignments = await _context.Assignments
            .Where(a => a.ExerciseId == exercise.Id)
            .ToListAsync(cancellationToken);
        if (assignments.Count > 0)
        {
            _context.Assignments.RemoveRange(assignments);
        }

        _context.Exercises.Remove(exercise);
    }
}
