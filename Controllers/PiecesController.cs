using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicoSaaS.Data;
using MusicoSaaS.Models;

namespace MusicoSaaS.Controllers;

[Authorize]
public class PiecesController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public PiecesController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index(Instrument? instrument, PieceType? type)
    {
        var userId = _userManager.GetUserId(User);
        var query = _context.Pieces.Where(p => p.UserId == userId);

        if(instrument.HasValue)
            query = query.Where(p => p.Instrument == instrument.Value);

        if(type.HasValue)
            query = query.Where(p => p.Type == type.Value);

        var pieces = await query
            .OrderBy(p => p.Instrument)
            .ThenBy(p => p.Title)
            .ToListAsync();

        var user = await _userManager.FindByIdAsync(userId!);
        ViewBag.IsPremium = user?.IsPremium ?? false;
        ViewBag.SelectedInstrument = instrument;
        ViewBag.SelectedType = type;

        return View(pieces);
    }

    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Title,Instrument,Type,Status,Tonalite,TargetTempo")] Piece piece)
    {
        var userId = _userManager.GetUserId(User)!;
        var user = await _userManager.FindByIdAsync(userId);

        var count = await _context.Pieces.CountAsync(p => p.UserId == userId);
        const int freeLimit = 5;

        if(!user!.IsPremium && count >= freeLimit)
        {
            ModelState.AddModelError("", $"Le plan gratuit est limité à {freeLimit} morceaux/gammes. Passe en Premium pour en ajouter davantage !");
        }

        if(!ModelState.IsValid) return View(piece);

        piece.UserId = userId;
        _context.Pieces.Add(piece);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if(id == null) return NotFound();

        var userId = _userManager.GetUserId(User);
        var piece = await _context.Pieces.FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId);
        if(piece == null) return NotFound();

        return View(piece);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Instrument,Type,Status,Tonalite,TargetTempo")] Piece piece)
    {
        if(id != piece.Id) return NotFound();

        var userId = _userManager.GetUserId(User);
        var existing = await _context.Pieces.FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId);
        if(existing == null) return NotFound();

        if(!ModelState.IsValid) return View(piece);

        existing.Title = piece.Title;
        existing.Instrument = piece.Instrument;
        existing.Type = piece.Type;
        existing.Status = piece.Status;
        existing.Tonalite = piece.Tonalite;
        existing.TargetTempo = piece.TargetTempo;

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if(id == null) return NotFound();

        var userId = _userManager.GetUserId(User);
        var piece = await _context.Pieces.FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId);
        if(piece == null) return NotFound();

        return View(piece);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var userId = _userManager.GetUserId(User);
        var piece = await _context.Pieces.FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId);
        if(piece != null)
        {
            _context.Pieces.Remove(piece);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}