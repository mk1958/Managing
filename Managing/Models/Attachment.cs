using System;
using System.Collections.Generic;

namespace Managing.Models;

public partial class Attachment
{
    public int AttachmentId { get; set; }

    public int? TaskId { get; set; }

    public string? FileName { get; set; }

    public string? FilePath { get; set; }

    public int? UploadedBy { get; set; }

    public DateTime? UploadedAt { get; set; }
}
