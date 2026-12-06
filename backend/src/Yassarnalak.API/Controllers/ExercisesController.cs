using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Yassarnalak.Application.Common.Models;
using Yassarnalak.Application.Features.Exercises;
using Yassarnalak.Application.Features.Exercises.DTOs;
using Yassarnalak.Domain.Exceptions;

namespace Yassarnalak.API.Controllers;

[ApiController]
[Route("api/exercises")]
[Authorize(Roles = "Specialist")]
public class ExercisesController : ControllerBase
{
    private readonly IExerciseService _exerciseService;

    public ExercisesController(IExerciseService exerciseService)
    {
        _exerciseService = exerciseService;
    }

    // #38
    [HttpPost]
    public async Task<IActionResult> CreateDraft(
        [FromBody] CreateExerciseDto dto,
        CancellationToken ct)
    {
        var specialistId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(specialistId))
        {
            return Unauthorized(new
            {
                success = false,
                data = (object?)null,
                message = "Invalid user identifier in token."
            });
        }

        try
        {
            var exercise = await _exerciseService.CreateDraftAsync(specialistId, dto, ct);

            // 201 must carry a Location header that points at GET /api/exercises/{id} (#40).
            return CreatedAtAction(
                nameof(GetById),
                new { id = exercise.Id },
            // 201 must carry a Location header that points at GET /api/exercises/{id} (#40).
            return CreatedAtAction(
                nameof(GetById),
                new { id = exercise.Id },
                ApiResponse<ExerciseDto>.Ok(exercise));
        }
        catch (DomainValidationException ex)
        {
            return BadRequest(new
            {
                success = false,
                data = (object?)null,
                message = ex.Message
            });
        }
    }

    // #39
    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] ExerciseListQuery query,
        CancellationToken ct)
    {
        var specialistId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(specialistId))
        {
            return Unauthorized(new
            {
                success = false,
                data = (object?)null,
                message = "Invalid user identifier in token."
            });
        }

        var result = await _exerciseService.ListMineAsync(specialistId, query, ct);

        return Ok(ApiResponse<PagedResult<ExerciseListItemDto>>.Ok(result));
    }

    // #40
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var specialistId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(specialistId))
        {
            return Unauthorized(new
            {
                success = false,
                data = (object?)null,
                message = "Invalid user identifier in token."
            });
        }

        var exercise = await _exerciseService.GetByIdAsync(specialistId, id, ct);

        return Ok(ApiResponse<ExerciseDto>.Ok(exercise));
    }

    // #41
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateExerciseDto dto,
        CancellationToken ct)
    {
        var specialistId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(specialistId))
        {
            return Unauthorized(new
            {
                success = false,
                data = (object?)null,
                message = "Invalid user identifier in token."
            });
        }

        var exercise = await _exerciseService.UpdateAsync(specialistId, id, dto, ct);

        return Ok(ApiResponse<ExerciseDto>.Ok(exercise));
    }
}
