using System;
using System.Collections.Generic;
using System.Text;

namespace Yassarnalak.Application.Features.Exercises.DTOs
{
    public class ExerciseTemplateDto
    {
        public string Id { get; set; } = null!;

        public string Name { get; set; } = null!;

        public string SkillArea { get; set; } = null!;

        public string Description { get; set; } = null!;

        public string LayoutKey { get; set; } = null!;

        public List<TemplateFieldDto> Fields { get; set; } = new();
    }
}
