using ClarkVoterPortal.Models;
using ClarkVoterPortal.Models.Voters;
using Microsoft.EntityFrameworkCore;

namespace ClarkVoterPortal.Services;

public interface IReportService
{
    Task<List<TurnoutRowViewModel>> GetTurnoutAsync();
    Task<List<PartyRowViewModel>> GetPartyBreakdownAsync(string? precinct);
}

public class ReportService : IReportService
{
    private readonly VotersDbContext _db;

    public ReportService(VotersDbContext db)
    {
        _db = db;
    }

    public async Task<List<TurnoutRowViewModel>> GetTurnoutAsync()
    {
        var rows = await _db.VoteHistories
            .GroupBy(v => v.ElectionCode)
            .Select(g => new TurnoutRowViewModel
            {
                ElectionCode = g.Key,
                Voted = g.Count(),
                Mail = g.Count(v => v.VoteType == "M"),
                Early = g.Count(v => v.VoteType == "E"),
                InPerson = g.Count(v => v.VoteType == "P")
            })
            .ToListAsync();

        foreach (var r in rows)
        {
            if (int.TryParse(r.ElectionCode.Substring(0, 2), out int yy))
                r.Year = 2000 + yy;

            r.ElectionType = r.ElectionCode.Substring(2, 1) switch
            {
                "G" => "General",
                "P" => "Primary",
                _ => "Special/Other"
            };
        }

        return rows.OrderByDescending(r => r.Year).ThenBy(r => r.ElectionCode).ToList();
    }
    public async Task<List<PartyRowViewModel>> GetPartyBreakdownAsync(string? precinct)
    {
        var query = _db.Voters.AsQueryable();
        if (!string.IsNullOrEmpty(precinct))
            query = query.Where(v => v.PrecinctNum == precinct);

        var rows = await query
            .GroupBy(v => v.Party ?? "Unknown")
            .Select(g => new PartyRowViewModel { Party = g.Key, Voters = g.Count() })
            .OrderByDescending(r => r.Voters)
            .ToListAsync();

        var total = rows.Sum(r => r.Voters);
        foreach (var r in rows)
            r.Percent = total == 0 ? 0 : 100.0 * r.Voters / total;

        return rows;
    }
}