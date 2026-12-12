using System;
using System.Collections.Generic;

namespace ClarkVoterPortal.Models.Voters;

public partial class Precinct
{
    public string PrecinctNum { get; set; } = null!;

    public string? Congress { get; set; }

    public string? Assembly { get; set; }

    public string? Senate { get; set; }

    public string? Commission { get; set; }

    public string? City { get; set; }
}
