namespace Capstone2026.Server.DTOs
{
    public class AddTaskCommentRequest
    {
        public string Content { get; set; } = string.Empty;
        public string? ParentCommentId { get; set; }
    }
}