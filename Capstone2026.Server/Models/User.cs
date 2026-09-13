using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;

namespace Capstone2026.Server.Models;

public partial class User : IdentityUser<int>
{
    public virtual ICollection<Assignment> Assignments { get; set; } = new List<Assignment>();

    public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();

    public virtual ICollection<Issue> IssueAssignedTos { get; set; } = new List<Issue>();

    public virtual ICollection<Issue> IssueCreatedBies { get; set; } = new List<Issue>();

    public virtual ICollection<ProjectUser> ProjectUsers { get; set; } = new List<ProjectUser>();
}
