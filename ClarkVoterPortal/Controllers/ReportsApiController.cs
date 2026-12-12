using ClarkVoterPortal.Models;
using ClarkVoterPortal.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClarkVoterPortal.Controllers;

[ApiController]
[Route("api/reports")]
public class ReportsApiController : ControllerBase
{
    private readonly IReportService _reports;

    public ReportsApiController(IReportService reports)
    {
        _reports = reports;
    }

    [HttpGet("turnout")]
    public async Task<ActionResult<List<TurnoutRowViewModel>>> GetTurnout()
    {
        return Ok(await _reports.GetTurnoutAsync());
    }

    [HttpGet("turnout/{electionCode}")]
    public async Task<ActionResult<TurnoutRowViewModel>> GetOne(string electionCode)
    {
        var rows = await _reports.GetTurnoutAsync();
        var row = rows.FirstOrDefault(r => r.ElectionCode == electionCode.ToUpper());
        if (row == null)
            return NotFound();
        return Ok(row);
    }
}