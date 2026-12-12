namespace ClarkVoterPortal.Models;

public class PrecinctSummaryViewModel
{
    public string PrecinctNum { get; set; } = "";
    public string? Assembly { get; set; }
    public string? Senate { get; set; }
    public int TotalVoters { get; set; }
    public int ActiveVoters { get; set; }
}