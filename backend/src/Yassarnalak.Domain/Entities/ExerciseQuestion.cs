namespace Yassarnalak.Domain.Entities;

public class ExerciseQuestion
{
    public string Question { get; set; } = string.Empty;

    public List<ExerciseOption> Options { get; set; } = new();

    public string? CorrectOptionId { get; set; }
}
