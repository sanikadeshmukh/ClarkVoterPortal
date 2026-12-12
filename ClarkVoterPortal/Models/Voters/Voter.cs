using System;
using System.Collections.Generic;

namespace ClarkVoterPortal.Models.Voters;

public partial class Voter
{
    public string RegistrationNum { get; set; } = null!;

    public string? Status { get; set; }

    public string? PrecinctNum { get; set; }

    public string? Assembly { get; set; }

    public string? Party { get; set; }

    public int? BirthYear { get; set; }

    public DateOnly? RegistrationDate { get; set; }

    public string? ZipCode { get; set; }

    public bool? IsConfidential { get; set; }

    public virtual ICollection<VoteHistory> VoteHistories { get; set; } = new List<VoteHistory>();
}
