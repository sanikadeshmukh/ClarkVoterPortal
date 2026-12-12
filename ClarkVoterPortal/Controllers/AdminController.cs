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
    // GET /Admin/Import: show the upload form
    public IActionResult Import()
    {
        return View();
    }

    // POST /Admin/Import: save the file, run the load
    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(50_000_000)]
    public async Task<IActionResult> Import(IFormFile? file)
    {
        string ext = file is null ? "" : Path.GetExtension(file.FileName).ToLowerInvariant();

        if (file is null || file.Length == 0)
            ModelState.AddModelError("", "Choose a file to upload.");
        else if (ext != ".txt" && ext != ".csv")
            ModelState.AddModelError("", "Only .txt or .csv files are allowed.");

        if (!ModelState.IsValid)
            return View();

        // The server picks the file name, never the user
        string path = Path.Combine(@"C:\data\imports", $"voters_{DateTime.Now:yyyyMMdd_HHmmss}{ext}");
        using (var stream = System.IO.File.Create(path))
        {
            await file!.CopyToAsync(stream);
        }

        try
        {
            _db.Database.SetCommandTimeout(300);
            await _db.Database.ExecuteSqlInterpolatedAsync($"EXEC dbo.usp_ImportVoterFile @Path = {path}");
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", "Import failed: " + ex.Message);
            return View();
        }

        TempData["Message"] = "Import finished. See the newest row below.";
        return RedirectToAction(nameof(ImportLog));
    }
}