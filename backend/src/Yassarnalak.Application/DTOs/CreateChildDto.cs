using System;
using System.Collections.Generic;
using System.Text;
using Yassarnalak.Domain.Enums;

namespace Yassarnalak.Application.DTOs
{
    public class CreateChildDto
    {
        public string Name { get; set; } = null!;

        public DateOnly BirthDate { get; set; }

        public string Gender { get; set; } = null!;

        public LearningDifficulty LearningDifficulty { get; set; } = LearningDifficulty.Unknown;

        public string? Email { get; set; }

        public string? Username { get; set; }

        public string Pin { get; set; } = null!;
    }
}

