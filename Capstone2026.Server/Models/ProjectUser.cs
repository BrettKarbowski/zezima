using System;
using System.Collections.Generic;

namespace Capstone2026.Server.Models;

public partial class ProjectUser
{
    public int UserId { get; set; }

    public int ProjectId { get; set; }

    public string Role { get; set; } = null!;

    public virtual Project Project { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
