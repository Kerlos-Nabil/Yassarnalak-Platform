namespace Yassarnalak.Application.DTOs;

public class AdminAnalyticsOverviewDto
{
    public Dictionary<string, int> UsersByRole { get; set; } = new();
    public int VerifiedProfessionals { get; set; }
    public int PendingProfessionals { get; set; }
    public int TotalChildren { get; set; }
    public Dictionary<string, int> ExercisesByStatus { get; set; } = new();
    public int AssignmentsTotal { get; set; }
    public int AssignmentsCompleted { get; set; }
    public double CompletionRate { get; set; }
}