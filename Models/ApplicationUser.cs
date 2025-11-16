using Microsoft.AspNetCore.Identity;
using System;

namespace TMCEnrollmentSystem.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? FullName { get; set; }
        public string? RoleName { get; set; }
        public string? UserId { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool HasFilledProfile { get; set; } = false;
    }
}