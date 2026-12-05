using System.ComponentModel.DataAnnotations;
using Yassarnalak.Domain.Enums;

namespace Yassarnalak.Application.Features.Exercises.DTOs;

public class CreateExerciseDto
{
    [Required]
    [StringLength(50)]
    public string TemplateId { get; set; } = null!;

    [Required]
    [StringLength(150)]
    public string Title { get; set; } = null!;

    public LearningDifficulty? LearningDifficulty { get; set; }

    [StringLength(50)]
    public string? SkillArea { get; set; }

    public SkillLevel? Level { get; set; }

    [MaxLength(5)]
    public List<ExerciseQuestionDto>? Questions { get; set; }

    [StringLength(200)]
    public string? AudioText { get; set; }

    [StringLength(1000)]
    public string? PrivateNote { get; set; }
}
