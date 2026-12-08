namespace Capstone2026.Server.Models
{
    public class SprintSnapshot
    {
        public int SprintSnapshotId { get; set; }
        public int BoardId { get; set; }
        public DateTime SnapshotDate { get; set; }

        // Sprint Metrics
        public int TotalTaskCount { get; set; }
        public int CompletedTaskCount { get; set; }
        public int ToDoTaskCount { get; set; }
        public int InProgressTaskCount { get; set; }
        public int InReviewTaskCount { get; set; }
        public int RemainingTaskCount { get; set; }

        // Relationships
        public Board Board { get; set; } = null!;
    }
}