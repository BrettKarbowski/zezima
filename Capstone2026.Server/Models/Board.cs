namespace Capstone2026.Server.Models
{
    public class Board
    {
        public int BoardId { get; set; }
        public int ProjectId { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? Status { get; set; }
        public bool IsArchived { get; set; }
        public string? SprintGoal { get; set; }

        // Relationships
        public Project Project { get; set; } = null!;
        public ICollection<Task> Tasks { get; set; } = new List<Task>();
    }
}
