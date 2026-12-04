using System.ComponentModel.DataAnnotations;

namespace Yassarnalak.Application.Features.Exercises.DTOs;

public class ExerciseQuestionDto
{
    [StringLength(500)]
    public string Question { get; set; } = string.Empty;

    [MaxLength(4)]
    public List<ExerciseOptionDto> Options { get; set; } = new();

    [StringLength(50)]
    public string? CorrectOptionId { get; set; }
}
