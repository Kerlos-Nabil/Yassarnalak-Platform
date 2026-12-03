using System;
using System.Collections.Generic;
using System.Text;
using Yassarnalak.Application.Features.Exercises.DTOs;

namespace Yassarnalak.Application.Features.Exercises
{
    public interface IExerciseTemplateService
    {
        Task<List<ExerciseTemplateDto>> GetAllAsync(CancellationToken ct = default);

        Task<ExerciseTemplateDto> GetByIdAsync(string id, CancellationToken ct = default);
    }

}
