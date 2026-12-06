using System.ComponentModel.DataAnnotations;

namespace Yassarnalak.Application.Features.Exercises.DTOs;

public class PublishExerciseDto
{
    // Nullable + [Required]: a missing value gives a 400 instead of silently
    // becoming "generate" (the 0 value).
    [Required]
    public AudioSource? AudioSource { get; set; }
}
