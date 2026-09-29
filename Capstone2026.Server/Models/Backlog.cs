namespace Capstone2026.Server.Models
{
    public class Backlog
    {
        public int BacklogId { get; set; }
        public int ProjectId { get; set; }

        // Relationships
        public Project Project { get; set; } = null!;
        public ICollection<Task> Tasks { get; set; } = new List<Task>();
    }
}
