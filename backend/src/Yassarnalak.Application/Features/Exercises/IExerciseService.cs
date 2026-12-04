using Yassarnalak.Application.Features.Exercises.DTOs;

namespace Yassarnalak.Application.Features.Exercises;

public interface IExerciseService
{
    Task<ExerciseDto> CreateDraftAsync(
        string specialistId,
        CreateExerciseDto dto,
        CancellationToken ct = default);
}
