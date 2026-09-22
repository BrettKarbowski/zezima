namespace Capstone2026.Server.Models
{
    public class Project
    {
        public int ProjectId { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? Description { get; set; }
        public string Name { get; set; } = string.Empty;
        public bool IsArchived { get; set; }

        // Relationships
        public Backlog Backlog { get; set; } = null!;
        public ICollection<ProjectMember> Members { get; set; } = new List<ProjectMember>();
        public ICollection<Board> Boards { get; set; } = new List<Board>();
    }
}
