using ClarkVoterPortal.Models;
using ClarkVoterPortal.Models.Voters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace ClarkVoterPortal.Controllers;

public class PrecinctsController : Controller
{
    private readonly VotersDbContext _db;

    public PrecinctsController(VotersDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var model = await _db.Precincts
            .OrderBy(p => p.PrecinctNum)
            .Select(p => new PrecinctSummaryViewModel
            {
                PrecinctNum = p.PrecinctNum,
                Assembly = p.Assembly,
                Senate = p.Senate,
                TotalVoters = _db.Voters.Count(v => v.PrecinctNum == p.PrecinctNum),
                ActiveVoters = _db.Voters.Count(v => v.PrecinctNum == p.PrecinctNum && v.Status == "A")
            })
            .ToListAsync();

        return View(model);
    }
}