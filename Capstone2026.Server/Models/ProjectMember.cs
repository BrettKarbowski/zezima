namespace Capstone2026.Server.Models
{
    public class ProjectMember
    {
        public int UserId { get; set; }
        public int ProjectId { get; set; }
        public string Role { get; set; } = "Member";

        // Relationships
        public User User { get; set; } = null!;
        public Project Project { get; set; } = null!;
    }
}
