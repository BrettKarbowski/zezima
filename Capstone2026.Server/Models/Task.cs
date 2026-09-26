using System.Text.Json;

namespace Capstone2026.Server.Models
{
    public class Task
    {
        public int TaskId { get; set; }
        public int BacklogId { get; set; }
        public int? BoardId { get; set; }
        public int CreatedById { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public JsonDocument? TaskDetails { get; set; }
        public JsonDocument? RevisionHistory { get; set; }
        public JsonDocument? Attachments { get; set; }
        public JsonDocument? Comments { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime LastUpdatedAt { get; set; }
        public bool IsArchived { get; set; }

        // Relationships
        public Backlog Backlog { get; set; } = null!;
        public Board? Board { get; set; } = null!;
        public User CreatedBy { get; set; } = null!;
        public ICollection<TaskAssignment> Assignments { get; set; } = new List<TaskAssignment>();
    }
}
