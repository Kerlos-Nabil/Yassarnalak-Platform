using Yassarnalak.Application.Features.Exercises.DTOs;
using Yassarnalak.Application.Interfaces;

namespace Yassarnalak.Application.Features.Exercises;

public class ExerciseTemplateService : IExerciseTemplateService
{
    private readonly IExerciseTemplateRepository _templates;

    public ExerciseTemplateService(IExerciseTemplateRepository templates)
    {
        _templates = templates;
    }

    public async Task<List<ExerciseTemplateDto>> GetAllAsync(CancellationToken ct = default)
    {
        var templates = await _templates.GetAllOrderedAsync(ct);
        return templates.Select(t => t.ToDto()).ToList();
    }

    public async Task<ExerciseTemplateDto> GetByIdAsync(string id, CancellationToken ct = default)
    {
        var template = await _templates.GetByIdReadOnlyAsync(id, ct)
            ?? throw new KeyNotFoundException($"Template '{id}' was not found.");

        return template.ToDto();
    }
}
