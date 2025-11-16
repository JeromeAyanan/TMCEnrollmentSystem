using System;

namespace TMCEnrollmentSystem.Models
{
    public class Document
    {
        public int Id { get; set; }
        public int EnrollmentId { get; set; }
        public Enrollment Enrollment { get; set; }

        public string? FileName { get; set; }
        public string? FilePath { get; set; }
        public DateTime UploadedAt { get; set; }
        public string? DocumentType { get; set; }
    }
}