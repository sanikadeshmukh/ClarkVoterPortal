using ClarkVoterPortal.Data;
using ClarkVoterPortal.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClarkVoterPortal.Controllers;

[Authorize(Roles = "Admin")]
public class PrecinctNotesController : Controller
{
    private readonly ApplicationDbContext _db;

    public PrecinctNotesController(ApplicationDbContext db)
    {
        _db = db;
    }

    // GET /PrecinctNotes: show the form and the existing notes
    public async Task<IActionResult> Index()
    {
        ViewData["Notes"] = await _db.PrecinctNotes
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync();
        return View(new PrecinctNote());
    }

    // POST /PrecinctNotes: save a new note
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index([Bind("PrecinctNum,Note")] PrecinctNote input)
    {
        if (!ModelState.IsValid)
        {
            ViewData["Notes"] = await _db.PrecinctNotes
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();
            return View(input);
        }

        input.CreatedBy = User.Identity?.Name;
        input.CreatedAt = DateTime.Now;
        _db.PrecinctNotes.Add(input);
        await _db.SaveChangesAsync();

        TempData["Message"] = "Note saved.";
        return RedirectToAction(nameof(Index));
    }
}