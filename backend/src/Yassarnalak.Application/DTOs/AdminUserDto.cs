using System;
using System.Collections.Generic;
using System.Text;

namespace Yassarnalak.Application.DTOs
{
    public class AdminUserDto
    {
        public string Id { get; set; }= string.Empty;
        public string FullName { get; set; }= string.Empty;
        public string? Email { get; set; }
        public string Role { get; set; } = string.Empty;
        public string Status { get; set; }= string.Empty;
        public string IsActive { get; set; } = string.Empty;
        public DateTimeOffset CreatedAt { get; set; }



    }
}
