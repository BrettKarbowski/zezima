using System;
using System.Collections.Generic;

namespace Capstone2026.Server.Models;

public partial class Assignment
{
    public int AssignmentId { get; set; }

    public int UserId { get; set; }

    public int IssueId { get; set; }

    public string FileName { get; set; } = null!;

    public string FilePath { get; set; } = null!;

    public virtual Issue Issue { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
