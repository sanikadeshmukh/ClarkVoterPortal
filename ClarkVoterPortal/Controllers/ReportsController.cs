using ClarkVoterPortal.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
namespace ClarkVoterPortal.Controllers;

[Authorize(Roles = "Admin,Analyst")]

public class ReportsController : Controller
{

    private readonly IReportService _reports;
    
    private readonly ILogger<ReportsController> _logger;

    public ReportsController(IReportService reports, ILogger<ReportsController> logger)
    {
        _reports = reports;
        _logger = logger;
    }

    

    public async Task<IActionResult> Turnout()
    {
        var rows = await _reports.GetTurnoutAsync();
        return View(rows);
    }

    public async Task<IActionResult> TurnoutCsv()
    {
        _logger.LogInformation("Turnout CSV exported by {User} at {Time}", User.Identity?.Name, DateTime.Now);
        var rows = await _reports.GetTurnoutAsync();

        var sb = new System.Text.StringBuilder();
        sb.AppendLine("ElectionCode,Year,Type,Voted,Mail,Early,InPerson");
        foreach (var r in rows)
            sb.AppendLine($"{r.ElectionCode},{r.Year},{r.ElectionType},{r.Voted},{r.Mail},{r.Early},{r.InPerson}");

        var bytes = System.Text.Encoding.UTF8.GetBytes(sb.ToString());
        return File(bytes, "text/csv", "turnout.csv");
    }
    public async Task<IActionResult> Party(string? precinct)
    {
        ViewData["Precinct"] = precinct;
        var rows = await _reports.GetPartyBreakdownAsync(precinct);
        return View(rows);
    }
    public IActionResult Live()
    {
        return View();
    }
}