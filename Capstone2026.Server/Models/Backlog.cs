namespace Capstone2026.Server.Models
{
    public class Backlog
    {
        public int BacklogId { get; set; }
        public int ProjectId { get; set; }

        // Relationships
        public Project Project { get; set; } = null!;
        public ICollection<Issue> Issues { get; set; } = new List<Issue>();
    }
}
