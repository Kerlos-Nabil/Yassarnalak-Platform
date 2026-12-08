
using Yassarnalak.Domain.Enums;
namespace Yassarnalak.Domain.Entities;

public class Child : ApplicationUser
{
    public string ParentId { get; set; } = null!;

    public string? DoctorId { get; set; }

    public string? SpecialistId { get; set; }

    public string? Nickname { get; set; }

    public DateOnly BirthDate { get; set; }

    public string Gender { get; set; } = null!;

    public string? Avatar { get; set; }

    public string? BirthCertificateUrl { get; set; }

    // Navigation Properties
    public Parent Parent { get; set; } = null!;

    public Doctor? Doctor { get; set; }

    public Specialist? Specialist { get; set; }

    public LearningDifficulty LearningDifficulty { get; set; } = LearningDifficulty.Unknown;

    public int Points { get; private set; }

    public int CurrentStreak { get; private set; }

    public int LongestStreak { get; private set; }

    public DateOnly? LastActivityDate { get; private set; }

    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();

    /// <summary>
    /// Awards points for a completed task and updates the child's daily streak in Egypt local dates.
    /// </summary>
    public void RecordTaskCompletion(DateOnly activityDate, int pointsEarned = 3)
    {
        if (pointsEarned < 0)
            throw new ArgumentOutOfRangeException(nameof(pointsEarned), "Points earned cannot be negative.");

        Points += pointsEarned;

        if (LastActivityDate is null)
        {
            CurrentStreak = 1;
            LastActivityDate = activityDate;
        }
        else if (activityDate == LastActivityDate.Value)
        {
            if (CurrentStreak == 0)
                CurrentStreak = 1;
        }
        else if (activityDate == LastActivityDate.Value.AddDays(1))
        {
            CurrentStreak += 1;
            LastActivityDate = activityDate;
        }
        else if (activityDate > LastActivityDate.Value)
        {
            CurrentStreak = 1;
            LastActivityDate = activityDate;
        }

        if (CurrentStreak > LongestStreak)
            LongestStreak = CurrentStreak;
    }
}
