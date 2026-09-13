using System;
using System.Collections.Generic;

namespace Capstone2026.Server.Models;

public partial class TaskStatus
{
    public int TaskStatusId { get; set; }

    public string TaskStatusName { get; set; } = null!;

    public virtual ICollection<Issue> Issues { get; set; } = new List<Issue>();
}
