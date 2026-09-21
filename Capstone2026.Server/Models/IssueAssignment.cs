namespace Capstone2026.Server.Models
{
    public class IssueAssignment
    {
        public int IssueId { get; set; }
        public int UserId { get; set; }
        public DateTime AssignedAt { get; set; }

        // Relationships
        public Issue Issue { get; set; } = null!;
        public User User { get; set; } = null!;
    }
}
