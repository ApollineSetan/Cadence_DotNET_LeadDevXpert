using Microsoft.AspNetCore.Identity;
using MusicoSaaS.Models;

namespace MusicoSaaS.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

        var existing = await userManager.FindByEmailAsync("demo@musico.app");
        if(existing != null) return;

        var demoUser = new ApplicationUser
        {
            UserName = "demo@musico.app",
            Email = "demo@musico.app",
            DisplayName = "Utilisateur Démo",
            EmailConfirmed = true,
            IsPremium = true
        };

        var result = await userManager.CreateAsync(demoUser, "Demo123!");
        if(!result.Succeeded) return;

        var piano = new Piece
        {
            Title = "Clair de Lune - Debussy",
            Instrument = Instrument.Piano,
            Type = PieceType.Morceau,
            Status = PieceStatus.EnCours,
            UserId = demoUser.Id
        };

        var gammeGuitare = new Piece
        {
            Title = "Gamme de Sol majeur",
            Instrument = Instrument.Guitare,
            Type = PieceType.Gamme,
            Status = PieceStatus.Maitrise,
            TargetTempo = 120,
            UserId = demoUser.Id
        };

        var chant = new Piece
        {
            Title = "Vocalises matinales",
            Instrument = Instrument.Chant,
            Type = PieceType.Gamme,
            Status = PieceStatus.EnCours,
            UserId = demoUser.Id
        };

        context.Pieces.AddRange(piano, gammeGuitare, chant);
        await context.SaveChangesAsync();

        var rnd = new Random(42);
        var pieces = new[] { piano, gammeGuitare, chant };

        for(int i = 0; i < 90; i++)
        {
            if(rnd.NextDouble() < 0.65)
            {
                int sessionsCount = rnd.Next(1, 3);
                for(int s = 0; s < sessionsCount; s++)
                {
                    var piece = pieces[rnd.Next(pieces.Length)];
                    context.PracticeSessions.Add(new PracticeSession
                    {
                        Date = DateTime.Today.AddDays(-i),
                        DurationMinutes = rnd.Next(10, 75),
                        DifficultyFelt = rnd.Next(1, 6),
                        TempoReached = piece.TargetTempo.HasValue
                            ? rnd.Next(60, piece.TargetTempo.Value)
                            : null,
                        PieceId = piece.Id
                    });
                }
            }
        }

        await context.SaveChangesAsync();
    }
}