using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Yassarnalak.Application.Common.Models;
using Yassarnalak.Application.Features.Exercises;
using Yassarnalak.Application.Features.Exercises.DTOs;

namespace Yassarnalak.API.Controllers;

[ApiController]
[Route("api/exercises")]
[Authorize(Roles = "Specialist")]
public class ExercisesController : ControllerBase
{
    // 5 MB file + multipart overhead. Larger requests are rejected before they are read.
    private const int MaxAudioRequestBytes = 6 * 1024 * 1024;

    private readonly IExerciseService _exerciseService;

    public ExercisesController(IExerciseService exerciseService)
    {
        _exerciseService = exerciseService;
    }

    // The id of the logged-in user, from the JWT. The middleware turns this exception into a 401.
    private string CurrentUserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? throw new UnauthorizedAccessException("Invalid user identifier in token.");

    // #38
    [HttpPost]
    public async Task<IActionResult> CreateDraft(
        [FromBody] CreateExerciseDto dto,
        CancellationToken ct)
    {
        var exercise = await _exerciseService.CreateDraftAsync(CurrentUserId, dto, ct);

        // 201 with a Location header pointing at GET /api/exercises/{id} (#40).
        return CreatedAtAction(
            nameof(GetById),
            new { id = exercise.Id },
            ApiResponse<ExerciseDto>.Ok(exercise));
    }

    // #39
    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] ExerciseListQuery query,
        CancellationToken ct)
    {
        var result = await _exerciseService.ListMineAsync(CurrentUserId, query, ct);

        return Ok(ApiResponse<PagedResult<ExerciseListItemDto>>.Ok(result));
    }

    // #40
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var exercise = await _exerciseService.GetByIdAsync(CurrentUserId, id, ct);

        return Ok(ApiResponse<ExerciseDto>.Ok(exercise));
    }

    // #41
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateExerciseDto dto,
        CancellationToken ct)
    {
        var exercise = await _exerciseService.UpdateAsync(CurrentUserId, id, dto, ct);

        return Ok(ApiResponse<ExerciseDto>.Ok(exercise));
    }

    // #42
    [HttpGet("{id:guid}/preview")]
    public async Task<IActionResult> Preview(Guid id, CancellationToken ct)
    {
        var preview = await _exerciseService.GetPreviewAsync(CurrentUserId, id, ct);

        return Ok(ApiResponse<ExercisePreviewDto>.Ok(preview));
    }

    // #43
    [HttpPost("{id:guid}/publish")]
    public async Task<IActionResult> Publish(
        Guid id,
        [FromBody] PublishExerciseDto dto,
        CancellationToken ct)
    {
        var exercise = await _exerciseService.PublishAsync(CurrentUserId, id, dto, ct);

        return Ok(ApiResponse<ExerciseDto>.Ok(exercise));
    }

    // #44
    [HttpPost("{id:guid}/audio")]
    [RequestSizeLimit(MaxAudioRequestBytes)]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> UploadAudio(
        Guid id,
        IFormFile file,
        CancellationToken ct)
    {
        // The controller translates the ASP.NET type (IFormFile) into a plain stream,
        // so the Application layer stays free of web types.
        await using var stream = file.OpenReadStream();

        var result = await _exerciseService.UploadAudioAsync(
            CurrentUserId,
            id,
            new AudioUploadDto
            {
                Content = stream,
                FileName = file.FileName,
                ContentType = file.ContentType
            },
            ct);

        return Ok(ApiResponse<AudioUploadResultDto>.Ok(result));
    }

    // #45
    [HttpPost("{id:guid}/duplicate")]
    public async Task<IActionResult> Duplicate(Guid id, CancellationToken ct)
    {
        var copy = await _exerciseService.DuplicateAsync(CurrentUserId, id, ct);

        return CreatedAtAction(
            nameof(GetById),
            new { id = copy.Id },
            ApiResponse<ExerciseDto>.Ok(copy));
    }

    // #46
    [HttpPost("{id:guid}/archive")]
    public async Task<IActionResult> Archive(Guid id, CancellationToken ct)
    {
        var exercise = await _exerciseService.ArchiveAsync(CurrentUserId, id, ct);

        return Ok(ApiResponse<ExerciseDto>.Ok(exercise));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _exerciseService.DeleteAsync(CurrentUserId, id, ct);

        return Ok(ApiResponse<object>.Ok(new { deleted = true }));
    }
}
