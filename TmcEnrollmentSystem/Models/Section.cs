using System.Collections.Generic;

namespace TMCEnrollmentSystem.Models
{
    public class Section
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public int CourseId { get; set; }
        public Course? Course { get; set; }

        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}