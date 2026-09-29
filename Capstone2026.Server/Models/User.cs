using Microsoft.AspNetCore.Identity;

namespace Capstone2026.Server.Models
{
    public class User : IdentityUser<int>
    {
        public ICollection<ProjectMember> ProjectMembers { get; set; } = new List<ProjectMember>();
        public ICollection<Task> CreatedTasks { get; set; } = new List<Task>();
        public ICollection<TaskAssignment> TaskAssignments { get; set; } = new List<TaskAssignment>();
    }
}
