using System;
using System.Collections.Generic;

namespace TMCEnrollmentSystem.Models
{
    public class Enrollment
    {
        public int Id { get; set; }
        public string? StudentId { get; set; }
        public ApplicationUser Student { get; set; }

        public int SectionId { get; set; }
        public Section? Section { get; set; }

        public DateTime DateApplied { get; set; }
        public EnrollmentStatus Status { get; set; } = EnrollmentStatus.Pending;

        public ICollection<Document> Documents { get; set; }
    }

    public enum EnrollmentStatus
    {
        Pending,
        Approved,
        Rejected,
        Ongoing,
        Withdrawn,
        Dropout
    }
}