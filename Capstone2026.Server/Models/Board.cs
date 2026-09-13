using System;
using System.Collections.Generic;

namespace Capstone2026.Server.Models;

public partial class Board
{
    public int BoardId { get; set; }

    public int ProjectId { get; set; }

    public string BoardName { get; set; } = null!;

    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public string Status { get; set; } = null!;

    public virtual ICollection<Issue> Issues { get; set; } = new List<Issue>();

    public virtual Project Project { get; set; } = null!;
}
