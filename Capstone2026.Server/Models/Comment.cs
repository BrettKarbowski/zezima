using System.Text.Json;

namespace Capstone2026.Server.Models
{
    public class Comment
    {
        public int CommentId { get; set; }
        public int IssueId { get; set; }
        public int UserId { get; set; }
        public int? ParentCommentId { get; set; }
        public JsonDocument? CommentData { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        // Relationships
        public Issue Issue { get; set; } = null!;
        public User User { get; set; } = null!;
        public Comment? ParentComment { get; set; }
        public ICollection<Comment> Replies { get; set; } = new List<Comment>();
    }
}
