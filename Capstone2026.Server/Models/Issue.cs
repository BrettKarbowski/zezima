using System.Text.Json;

namespace Capstone2026.Server.Models
{
    public class Issue
    {
        public int IssueId { get; set; }
        public int BoardId { get; set; }
        public int CreatedById { get; set; }
        public string Description { get; set; } = string.Empty;
        public JsonDocument? IssueDetails { get; set; }
        public JsonDocument? RevisionHistory { get; set; }
        public JsonDocument? Attachments { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime LastUpdatedAt { get; set; }

        // Relationships
        public Board Board { get; set; } = null!;
        public User CreatedBy { get; set; } = null!;
        public ICollection<IssueAssignment> Assignments { get; set; } = new List<IssueAssignment>();
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    }
}
