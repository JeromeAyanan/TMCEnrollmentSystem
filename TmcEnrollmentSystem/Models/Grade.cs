namespace TMCEnrollmentSystem.Models
{
    public class Grade
    {
        public int Id { get; set; }
        public int SubjectId { get; set; }
        public Subject? Subject { get; set; }

        public string? StudentUserId { get; set; }
        public ApplicationUser? Student { get; set; }

        public int InstructorId { get; set; }
        public double Score { get; set; }
        public string? Remarks { get; set; }
    }
}