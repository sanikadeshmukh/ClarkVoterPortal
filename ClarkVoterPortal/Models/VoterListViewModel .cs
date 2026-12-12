namespace ClarkVoterPortal.Models;

public class VoterRow
{
    public string? PrecinctNum { get; set; }
    public string? Party { get; set; }
    public string? Status { get; set; }
    public int? BirthYear { get; set; }
    public DateOnly? RegistrationDate { get; set; }
}

public class VoterListViewModel
{
    public List<VoterRow> Rows { get; set; } = new();

    // current filters and sort
    public string? Precinct { get; set; }
    public string? Party { get; set; }
    public string Sort { get; set; } = "regdate_desc";

    // paging
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 25;
    public int TotalCount { get; set; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);

    // dropdown choices
    public List<string> Precincts { get; set; } = new();
    public List<string> Parties { get; set; } = new();
}