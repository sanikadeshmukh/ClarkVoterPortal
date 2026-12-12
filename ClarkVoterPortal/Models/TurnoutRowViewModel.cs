namespace ClarkVoterPortal.Models;

public class TurnoutRowViewModel
{
    public string ElectionCode { get; set; } = "";
    public int? Year { get; set; }
    public string? ElectionType { get; set; }
    public int Voted { get; set; }
    public int Mail { get; set; }
    public int Early { get; set; }
    public int InPerson { get; set; }
}