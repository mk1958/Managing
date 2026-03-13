using System;
using System.Collections.Generic;

namespace Managing.Models;

public partial class TaskHistory
{
    public int HistoryId { get; set; }

    public int? TaskId { get; set; }

    public string? OldStatus { get; set; }

    public string? NewStatus { get; set; }

    public int? ChangedBy { get; set; }

    public DateTime? ChangedDate { get; set; }
}
