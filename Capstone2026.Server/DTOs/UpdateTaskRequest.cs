using System.Text.Json;

namespace Capstone2026.Server.DTOs
{
    public class UpdateTaskRequest
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int? BoardId { get; set; }
        public JsonElement? TaskDetails { get; set; }
        public JsonElement? Attachments { get; set; }
        public List<int>? AssigneeIds { get; set; }
    }
}