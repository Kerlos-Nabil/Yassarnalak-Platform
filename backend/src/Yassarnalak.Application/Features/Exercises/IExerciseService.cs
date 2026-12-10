using Yassarnalak.Application.Common.Models;
using Yassarnalak.Application.Features.Exercises.DTOs;

namespace Yassarnalak.Application.Features.Exercises;

public interface IExerciseService
{
    Task<ExerciseDto> CreateDraftAsync(
        string specialistId,
        CreateExerciseDto dto,
        CancellationToken ct = default);

    Task<PagedResult<ExerciseListItemDto>> ListMineAsync(
        string specialistId,
        ExerciseListQuery query,
        CancellationToken ct = default);

    Task<ExerciseDto> GetByIdAsync(
        string specialistId,
        Guid id,
        CancellationToken ct = default);

    Task<ExerciseDto> UpdateAsync(
        string specialistId,
        Guid id,
        UpdateExerciseDto dto,
        CancellationToken ct = default);

    Task<ExercisePreviewDto> GetPreviewAsync(
        string specialistId,
        Guid id,
        CancellationToken ct = default);

    Task<ExerciseDto> PublishAsync(
        string specialistId,
        Guid id,
        PublishExerciseDto dto,
        CancellationToken ct = default);

    // #44
    Task<AudioUploadResultDto> UploadAudioAsync(
        string specialistId,
        Guid id,
        AudioUploadDto upload,
        CancellationToken ct = default);

    // #45
    Task<ExerciseDto> DuplicateAsync(
        string specialistId,
        Guid id,
        CancellationToken ct = default);

    // #46
    Task<ExerciseDto> ArchiveAsync(
        string specialistId,
        Guid id,
        CancellationToken ct = default);

    Task DeleteAsync(
        string specialistId,
        Guid id,
        CancellationToken ct = default);
}
