namespace Capstone2026.Server.Models
{
    public class KanbanTask
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Status { get; set; } = "ToDo"; // Default status is "ToDo"
        public int Position { get; set; } // Position in the Kanban board
    }
}
