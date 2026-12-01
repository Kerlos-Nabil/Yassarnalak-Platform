using System;
using System.Collections.Generic;
using System.Text;
using Yassarnalak.Domain.Enums;

namespace Yassarnalak.Application.DTOs
{
    public class UpdateChildDto
    {
        public string Name { get; set; } = null!;

        public DateOnly BirthDate { get; set; }

        public LearningDifficulty LearningDifficulty { get; set; }

        public string? Avatar { get; set; }
    }
}
