using System;
using System.Collections.Generic;

namespace ClarkVoterPortal.Models.Voters;

public partial class ImportLog
{
    public int ImportId { get; set; }

    public string FileName { get; set; } = null!;

    public DateTime LoadedAt { get; set; }

    public int? RowsLoaded { get; set; }

    public string? Notes { get; set; }

    public int? RowsRejected { get; set; }
}
