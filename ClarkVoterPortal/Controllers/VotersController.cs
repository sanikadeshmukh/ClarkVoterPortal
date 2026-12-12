using ClarkVoterPortal.Models;
using ClarkVoterPortal.Models.Voters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClarkVoterPortal.Controllers;

[Authorize(Roles = "Admin,Analyst")]
public class VotersController : Controller
{
    private readonly VotersDbContext _db;

    public VotersController(VotersDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(string? precinct, string? party, string sort = "regdate_desc", int page = 1)
    {
        // 1. Start with non-confidential voters only
        var query = _db.Voters
            .AsNoTracking()
            .Where(v => v.IsConfidential != true);

        // 2. Filters
        if (!string.IsNullOrEmpty(precinct))
            query = query.Where(v => v.PrecinctNum == precinct);
        if (!string.IsNullOrEmpty(party))
            query = query.Where(v => v.Party == party);

        // 3. Sort
        query = sort switch
        {
            "regdate_asc" => query.OrderBy(v => v.RegistrationDate),
            "birth_asc" => query.OrderBy(v => v.BirthYear),
            "birth_desc" => query.OrderByDescending(v => v.BirthYear),
            _ => query.OrderByDescending(v => v.RegistrationDate)
        };

        // 4. Paging
        var model = new VoterListViewModel { Precinct = precinct, Party = party, Sort = sort };
        model.TotalCount = await query.CountAsync();
        model.Page = Math.Clamp(page, 1, Math.Max(1, model.TotalPages));

        model.Rows = await query
            .Skip((model.Page - 1) * model.PageSize)
            .Take(model.PageSize)
            .Select(v => new VoterRow
            {
                PrecinctNum = v.PrecinctNum,
                Party = v.Party,
                Status = v.Status,
                BirthYear = v.BirthYear,
                RegistrationDate = v.RegistrationDate
            })
            .ToListAsync();

        // 5. Dropdown choices
        model.Precincts = await _db.Voters.Select(v => v.PrecinctNum!).Distinct().OrderBy(p => p).ToListAsync();
        model.Parties = await _db.Voters.Select(v => v.Party!).Distinct().OrderBy(p => p).ToListAsync();

        return View(model);
    }
}