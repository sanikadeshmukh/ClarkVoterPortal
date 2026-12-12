using System;
using System.Collections.Generic;

namespace ClarkVoterPortal.Models.Voters;

public partial class Party
{
    public string Code { get; set; } = null!;

    public string? Description { get; set; }
}
