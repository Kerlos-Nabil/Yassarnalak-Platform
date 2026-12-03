using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Yassarnalak.Application.Common.Models;
using Yassarnalak.Application.Features.Exercises;
using Yassarnalak.Application.Features.Exercises.DTOs;

namespace Yassarnalak.API.Controllers;

[ApiController]
[Route("api/exercise-templates")]
[Authorize(Roles = "Specialist")]
public class ExerciseTemplatesController : ControllerBase
{
    private readonly IExerciseTemplateService _templateService;

    public ExerciseTemplatesController(IExerciseTemplateService templateService)
    {
        _templateService = templateService;
    }

    // #36
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var templates = await _templateService.GetAllAsync(ct);
        return Ok(ApiResponse<List<ExerciseTemplateDto>>.Ok(templates));
    }

    // #37
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id, CancellationToken ct)
    {
        try
        {
            var template = await _templateService.GetByIdAsync(id, ct);
            return Ok(ApiResponse<ExerciseTemplateDto>.Ok(template));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { success = false, data = (object?)null, message = ex.Message });
        }
    }
}
