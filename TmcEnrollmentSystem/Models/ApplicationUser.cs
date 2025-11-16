using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;

namespace TMCEnrollmentSystem.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? FullName { get; set; }
        public string? RoleName { get; set; }
        public string? StudentId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool HasFilledProfile { get; set; } = false;

        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
        public ICollection<Grade> Grades { get; set; } = new List<Grade>();
    }
}