using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MusicoSaaS.Models;
using MusicoSaaS.Services;
using MusicoSaaS.ViewModels;

namespace MusicoSaaS.Controllers;

[Authorize]
public class DashboardController : Controller
{
    private readonly ProgressService _progress;
    private readonly UserManager<ApplicationUser> _userManager;

    public DashboardController(ProgressService progress, UserManager<ApplicationUser> userManager)
    {
        _progress = progress;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index(int? year, int? pieceId, Instrument? instrument, PieceType? type)
    {
        var userId = _userManager.GetUserId(User)!;
        var selectedYear = year ?? DateTime.Today.Year;

        var vm = new DashboardViewModel
        {
            DailyMinutes = await _progress.GetDailyMinutesForYearAsync(userId, selectedYear, pieceId, instrument, type),
            DailyDetails = await _progress.GetDailySessionDetailsForYearAsync(userId, selectedYear, pieceId, instrument, type),
            CurrentStreak = await _progress.GetCurrentStreakAsync(userId, pieceId, instrument, type),
            LongestStreak = await _progress.GetLongestStreakAsync(userId, pieceId, instrument, type),
            TotalMinutes = await _progress.GetTotalMinutesAsync(userId, pieceId, instrument, type),
            MostPracticedPiece = await _progress.GetMostPracticedPieceAsync(userId),
            Year = selectedYear,
            SelectedPieceId = pieceId,
            SelectedInstrument = instrument,
            SelectedType = type,
            UserPieces = await _progress.GetUserPiecesAsync(userId)
        };

        return View(vm);
    }
}