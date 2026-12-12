using System;
using System.Collections.Generic;

namespace ClarkVoterPortal.Models.Voters;

public partial class VoteType
{
    public string Code { get; set; } = null!;

    public string? Description { get; set; }
}
