using System;
using System.Collections.Generic;

namespace Capstone2026.Server.Models;

public partial class IssueType
{
    public int IssueTypeId { get; set; }

    public string IssueTypeName { get; set; } = null!;
}
