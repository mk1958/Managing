using System;
using System.Collections.Generic;

namespace Managing.Models;

public partial class ActivityLog
{
    public int LogId { get; set; }

    public int? UserId { get; set; }

    public string? Action { get; set; }

    public DateTime? ActionDate { get; set; }
}
