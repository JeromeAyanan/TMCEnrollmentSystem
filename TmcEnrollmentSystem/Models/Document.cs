namespace TMCEnrollmentSystem.Models
{
    public class Document
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? FilePath { get; set; }
        public DateTime UploadDate { get; set; } = DateTime.UtcNow;

        public int EnrollmentId { get; set; }
        public Enrollment? Enrollment { get; set; }
    }
}