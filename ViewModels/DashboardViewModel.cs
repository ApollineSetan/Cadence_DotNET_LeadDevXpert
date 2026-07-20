using MusicoSaaS.Models;

namespace MusicoSaaS.ViewModels;

public class DashboardViewModel
{
	public Dictionary<DateOnly, int> DailyMinutes { get; set; } = new();
	public Dictionary<DateOnly, List<(string PieceTitle, int Minutes, int Difficulty)>> DailyDetails { get; set; } = new();
	public int CurrentStreak { get; set; }
	public int LongestStreak { get; set; }
	public int TotalMinutes { get; set; }
	public Piece? MostPracticedPiece { get; set; }
	public int Year { get; set; }
	public int? SelectedPieceId { get; set; }
	public Instrument? SelectedInstrument { get; set; }
	public PieceType? SelectedType { get; set; }
	public List<Piece> UserPieces { get; set; } = new();
}