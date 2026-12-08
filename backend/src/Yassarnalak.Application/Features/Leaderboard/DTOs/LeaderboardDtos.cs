namespace Yassarnalak.Application.Features.Leaderboard.DTOs;

public class LeaderboardEntryDto
{
    public int Rank { get; set; }

    public string ChildId { get; set; } = null!;

    public string DisplayName { get; set; } = null!;

    public string? Avatar { get; set; }

    public int Points { get; set; }

    public int CurrentStreak { get; set; }

    public int LongestStreak { get; set; }

    public bool IsMine { get; set; }
}

public class LeaderboardResponseDto
{
    public List<LeaderboardEntryDto> TopThree { get; set; } = new();

    public List<LeaderboardEntryDto> Entries { get; set; } = new();

    public List<LeaderboardEntryDto> MyChildren { get; set; } = new();

    public int TotalRankedChildren { get; set; }
}
