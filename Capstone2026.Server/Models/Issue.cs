using System;
using System.Collections.Generic;

namespace Capstone2026.Server.Models;

public partial class Issue
{
    public int IssueId { get; set; }

    public int ProjectId { get; set; }

    public int? BoardId { get; set; }

    public int CreatedById { get; set; }

    public int? AssignedToId { get; set; }

    public int? PriorityId { get; set; }

    public int StatusId { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public virtual User? AssignedTo { get; set; }

    public virtual ICollection<Assignment> Assignments { get; set; } = new List<Assignment>();

    public virtual Board? Board { get; set; }

    public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();

    public virtual User CreatedBy { get; set; } = null!;

    public virtual Priority? Priority { get; set; }

    public virtual Project Project { get; set; } = null!;

    public virtual TaskStatus Status { get; set; } = null!;
}
