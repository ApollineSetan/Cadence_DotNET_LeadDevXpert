using Microsoft.EntityFrameworkCore;
using MusicoSaaS.Data;
using MusicoSaaS.Models;

namespace MusicoSaaS.Services;

public class ProgressService
{
    private readonly ApplicationDbContext _context;

    public ProgressService(ApplicationDbContext context)
    {
        _context = context;
    }

    private IQueryable<PracticeSession> FilterSessions(IQueryable<PracticeSession> query, int? pieceId, Instrument? instrument, PieceType? type)
    {
        if(pieceId.HasValue)
            query = query.Where(s => s.PieceId == pieceId.Value);

        if(instrument.HasValue)
            query = query.Where(s => s.Piece!.Instrument == instrument.Value);

        if(type.HasValue)
            query = query.Where(s => s.Piece!.Type == type.Value);

        return query;
    }

    public async Task<Dictionary<DateOnly, int>> GetDailyMinutesForYearAsync(string userId, int year, int? pieceId = null, Instrument? instrument = null, PieceType? type = null)
    {
        var start = new DateTime(year, 1, 1);
        var end = new DateTime(year, 12, 31);

        var query = _context.PracticeSessions
            .Where(s => s.Piece!.UserId == userId && s.Date >= start && s.Date <= end);

        query = FilterSessions(query, pieceId, instrument, type);

        var sessions = await query
            .GroupBy(s => s.Date.Date)
            .Select(g => new { Day = g.Key, Total = g.Sum(s => s.DurationMinutes) })
            .ToListAsync();

        var result = new Dictionary<DateOnly, int>();
        for(var d = DateOnly.FromDateTime(start); d <= DateOnly.FromDateTime(end); d = d.AddDays(1))
            result[d] = 0;

        foreach(var s in sessions)
            result[DateOnly.FromDateTime(s.Day)] = s.Total;

        return result;
    }

    public async Task<Dictionary<DateOnly, List<(string PieceTitle, int Minutes, int Difficulty)>>> GetDailySessionDetailsForYearAsync(string userId, int year, int? pieceId = null, Instrument? instrument = null, PieceType? type = null)
    {
        var start = new DateTime(year, 1, 1);
        var end = new DateTime(year, 12, 31);

        var query = _context.PracticeSessions
            .Include(s => s.Piece)
            .Where(s => s.Piece!.UserId == userId && s.Date >= start && s.Date <= end);

        query = FilterSessions(query, pieceId, instrument, type);

        var sessions = await query.ToListAsync();

        var result = new Dictionary<DateOnly, List<(string, int, int)>>();

        foreach(var s in sessions)
        {
            var day = DateOnly.FromDateTime(s.Date.Date);
            if(!result.ContainsKey(day))
                result[day] = new List<(string, int, int)>();

            result[day].Add((s.Piece!.Title, s.DurationMinutes, s.DifficultyFelt));
        }

        return result;
    }

    public async Task<int> GetCurrentStreakAsync(string userId, int? pieceId = null, Instrument? instrument = null, PieceType? type = null)
    {
        var query = _context.PracticeSessions.Where(s => s.Piece!.UserId == userId);
        query = FilterSessions(query, pieceId, instrument, type);

        var practiceDays = await query
            .Select(s => s.Date.Date)
            .Distinct()
            .OrderByDescending(d => d)
            .ToListAsync();

        int streak = 0;
        var expected = DateTime.Today;
        foreach(var day in practiceDays)
        {
            if(day == expected) { streak++; expected = expected.AddDays(-1); }
            else break;
        }
        return streak;
    }

    public async Task<int> GetLongestStreakAsync(string userId, int? pieceId = null, Instrument? instrument = null, PieceType? type = null)
    {
        var query = _context.PracticeSessions.Where(s => s.Piece!.UserId == userId);
        query = FilterSessions(query, pieceId, instrument, type);

        var days = await query
            .Select(s => s.Date.Date)
            .Distinct()
            .OrderBy(d => d)
            .ToListAsync();

        int longest = 0, current = 0;
        DateTime? prev = null;

        foreach(var day in days)
        {
            current = (prev.HasValue && day == prev.Value.AddDays(1)) ? current + 1 : 1;
            longest = Math.Max(longest, current);
            prev = day;
        }
        return longest;
    }

    public async Task<Piece?> GetMostPracticedPieceAsync(string userId)
    {
        return await _context.Pieces
            .Where(p => p.UserId == userId)
            .OrderByDescending(p => p.Sessions.Sum(s => s.DurationMinutes))
            .FirstOrDefaultAsync();
    }

    public async Task<int> GetTotalMinutesAsync(string userId, int? pieceId = null, Instrument? instrument = null, PieceType? type = null)
    {
        var query = _context.PracticeSessions.Where(s => s.Piece!.UserId == userId);
        query = FilterSessions(query, pieceId, instrument, type);

        return await query.SumAsync(s => s.DurationMinutes);
    }

    public async Task<List<Piece>> GetUserPiecesAsync(string userId)
    {
        return await _context.Pieces
            .Where(p => p.UserId == userId)
            .OrderBy(p => p.Title)
            .ToListAsync();
    }
}