using System;
using System.Collections.Generic;
using System.Text;

namespace Yassarnalak.Application.Features.Exercises.DTOs
{
    public class TemplateFieldDto
    {
        public string Key { get; set; } = null!;

        public string Label { get; set; } = null!;

        public bool Required { get; set; }

        public string? HelpText { get; set; }

        public int? Min { get; set; }

        public int? Max { get; set; }
    }
}
