using System.ComponentModel.DataAnnotations;

namespace Capstone2026.Server.DTOs
{
    public class CreateSprintRequest
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        [StringLength(2000)]
        public string? Goal { get; set; }
    }
}
