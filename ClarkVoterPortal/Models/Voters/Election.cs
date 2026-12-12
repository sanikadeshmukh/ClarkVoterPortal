using System;
using System.Collections.Generic;

namespace ClarkVoterPortal.Models.Voters;

public partial class Election
{
    public string ElectionCode { get; set; } = null!;

    public int? ElectionYear { get; set; }

    public string? ElectionType { get; set; }
}
