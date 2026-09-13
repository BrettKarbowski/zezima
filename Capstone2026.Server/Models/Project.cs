using System;
using System.Collections.Generic;

namespace Capstone2026.Server.Models;

public partial class Project
{
    public int ProjectId { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ProjectDescription { get; set; }

    public string ProjectName { get; set; } = null!;

    public virtual ICollection<Board> Boards { get; set; } = new List<Board>();

    public virtual ICollection<Issue> Issues { get; set; } = new List<Issue>();

    public virtual ICollection<ProjectUser> ProjectUsers { get; set; } = new List<ProjectUser>();
}
