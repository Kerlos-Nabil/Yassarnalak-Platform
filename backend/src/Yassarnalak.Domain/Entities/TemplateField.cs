using System;
using System.Collections.Generic;
using System.Text;

namespace Yassarnalak.Domain.Entities
{
    public class TemplateField
    {
        public string key { get; set; } = null!;

        public string Label { get; set; } = null!;

        public bool Required { get; set; }

        public string? HelpText { get; set; }

        public int? Min { get; set; }

        public int? Max { get; set; }
    }
}
