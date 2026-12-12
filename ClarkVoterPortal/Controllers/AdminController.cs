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
}