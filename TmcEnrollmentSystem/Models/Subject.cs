using System.Collections.Generic;

namespace TMCEnrollmentSystem.Models
{
    public class Subject
    {
        public int Id { get; set; }
        public string? Code { get; set; }
        public string? Title { get; set; }
        public int Units { get; set; }

        public ICollection<Grade> Grades { get; set; } = new List<Grade>();
    }
}