using System.ComponentModel.DataAnnotations;

namespace MusicoSaaS.Models;

public class PracticeSession
{
    public int Id { get; set; }

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Date d'entraînement")]
    public DateTime Date { get; set; } = DateTime.Today;

    [Required]
    [Range(1, 600, ErrorMessage = "Entre 1 et 600 minutes")]
    [Display(Name = "Durée (minutes)")]
    public int DurationMinutes { get; set; }

    [Range(20, 300)]
    [Display(Name = "Tempo atteint (BPM)")]
    public int? TempoReached { get; set; }

    [Range(1, 5)]
    [Display(Name = "Difficulté ressentie")]
    public int DifficultyFelt { get; set; } = 3;

    [Required]
    [Display(Name = "Titre de l'entraînement")]
    public int PieceId { get; set; }
    public Piece? Piece { get; set; }
}