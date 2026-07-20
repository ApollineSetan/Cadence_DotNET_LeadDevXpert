using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicoSaaS.Data;
using MusicoSaaS.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace MusicoSaaS.Controllers;

[Authorize]
public class PracticeSessionsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public PracticeSessionsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Create()
    {
        var userId = _userManager.GetUserId(User);
        var pieces = await _context.Pieces
            .Where(p => p.UserId == userId)
            .OrderBy(p => p.Title)
            .ToListAsync();

        if(!pieces.Any())
        {
            TempData["Info"] = "Ajoute d'abord un morceau ou une gamme dans ton répertoire.";
            return RedirectToAction("Create", "Pieces");
        }

        ViewBag.Pieces = new SelectList(pieces, "Id", "Title");
        return View(new PracticeSession());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Date,DurationMinutes,TempoReached,DifficultyFelt,PieceId")] PracticeSession session)
    {
        var userId = _userManager.GetUserId(User);

        var pieceOwned = await _context.Pieces.AnyAsync(p => p.Id == session.PieceId && p.UserId == userId);
        if(!pieceOwned) ModelState.AddModelError("", "Morceau invalide.");

        if(!ModelState.IsValid)
        {
            var pieces = await _context.Pieces.Where(p => p.UserId == userId).ToListAsync();
            ViewBag.Pieces = new SelectList(pieces, "Id", "Title", session.PieceId);
            return View(session);
        }

        _context.PracticeSessions.Add(session);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Session enregistrée, bravo pour la pratique ! 🎶";
        return RedirectToAction("Index", "Dashboard");
    }
}