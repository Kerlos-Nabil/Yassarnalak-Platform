using System.ComponentModel.DataAnnotations;

namespace Yassarnalak.Application.Features.Assignments.DTOs;

public class AssignExerciseDto
{
    // Child ids are strings (Identity user ids). Blank entries are ignored by the service.
    [Required]
    [MinLength(1)]
    [MaxLength(50)]
    public List<string> ChildIds { get; set; } = new();
}
