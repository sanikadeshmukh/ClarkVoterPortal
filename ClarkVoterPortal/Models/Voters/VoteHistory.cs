using System;
using System.Collections.Generic;

namespace ClarkVoterPortal.Models.Voters;

public partial class VoteHistory
{
    public string RegistrationNum { get; set; } = null!;

    public string ElectionCode { get; set; } = null!;

    public string? VoteType { get; set; }

    public virtual Voter RegistrationNumNavigation { get; set; } = null!;
}
