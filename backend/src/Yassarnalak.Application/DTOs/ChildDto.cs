using System;
using System.Collections.Generic;
using System.Text;
using Yassarnalak.Domain.Enums;

namespace Yassarnalak.Application.DTOs
{
    public class ChildDto
    {
        public string Id { get; set; } = null!;

        public string Name { get; set; } = null!;

        public DateOnly BirthDate { get; set; }

        public string AgeText { get; set; } = null!;

        public string Gender { get; set; } = null!;

        public LearningDifficulty LearningDifficulty { get; set; }

        public bool IsActive { get; set; }

        public string? Email { get; set; }

        public string Username { get; set; } = null!;

        public string? Avatar { get; set; }

        public int Points { get; set; }

        public int CurrentStreak { get; set; }

        public int LongestStreak { get; set; }
    }
}
