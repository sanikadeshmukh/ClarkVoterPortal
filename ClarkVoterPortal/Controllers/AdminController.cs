using ClarkVoterPortal.Models.Voters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClarkVoterPortal.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly VotersDbContext _db;

    public AdminController(VotersDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> ImportLog()
    {
        var logs = await _db.ImportLogs
            .OrderByDescending(l => l.LoadedAt)
            .ToListAsync();
        return View(logs);
    }
    public async Task<IActionResult> DataQuality()
    {
        int maxBirthYear = DateTime.Now.Year - 17;

        var checks = new List<(string Check, int Count)>
        {
            ("Total voters", await _db.Voters.CountAsync()),
            ("Missing birth year", await _db.Voters.CountAsync(v => v.BirthYear == null)),
            ("Birth year out of range (before 1900 or too young)",
                await _db.Voters.CountAsync(v => v.BirthYear < 1900 || v.BirthYear > maxBirthYear)),
            ("Missing registration date", await _db.Voters.CountAsync(v => v.RegistrationDate == null)),
            ("Missing party", await _db.Voters.CountAsync(v => v.Party == null || v.Party == "")),
            ("Never voted in any election in the file",
                await _db.Voters.CountAsync(v => !v.VoteHistories.Any())),
            ("Confidential (hidden from browse page)", await _db.Voters.CountAsync(v => v.IsConfidential == true))
        };

        return View(checks);
    }
}