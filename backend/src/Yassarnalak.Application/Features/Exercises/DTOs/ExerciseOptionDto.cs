using System.ComponentModel.DataAnnotations;

namespace Yassarnalak.Application.Features.Exercises.DTOs;

public class ExerciseOptionDto
{
    [Required]
    [StringLength(50)]
    public string Id { get; set; } = null!;

    // Not [Required]: a draft may contain an empty option.
    // "No empty option" is a PUBLISH rule.
    [StringLength(200)]
    public string Text { get; set; } = string.Empty;
}
