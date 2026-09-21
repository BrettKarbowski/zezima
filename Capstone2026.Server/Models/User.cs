using Microsoft.AspNetCore.Identity;

namespace Capstone2026.Server.Models
{
    public class User : IdentityUser<int>
    {
        public ICollection<ProjectMember> ProjectMembers { get; set; } = new List<ProjectMember>();
        public ICollection<Issue> CreatedIssues { get; set; } = new List<Issue>();
        public ICollection<IssueAssignment> IssueAssignments { get; set; } = new List<IssueAssignment>();
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    }
}
