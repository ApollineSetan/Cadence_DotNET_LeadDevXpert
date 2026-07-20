using System.ComponentModel.DataAnnotations;

namespace MusicoSaaS.Models;

public class Piece
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le titre est requis.")]
    [StringLength(150, ErrorMessage = "Le titre ne peut pas dépasser 150 caractères.")]
    [Display(Name = "Titre")]
    public string Title { get; set; } = "";

    [Required]
    [Display(Name = "Instrument")]
    public Instrument Instrument { get; set; }

    [Required]
    [Display(Name = "Type")]
    public PieceType Type { get; set; }

    [Display(Name = "Statut")]
    public PieceStatus Status { get; set; } = PieceStatus.ADecouvrir;

    [StringLength(50)]
    [Display(Name = "Tonalité")]
    public string? Tonalite { get; set; }

    [Range(20, 300)]
    [Display(Name = "Tempo cible (BPM)")]
    public int? TargetTempo { get; set; }

    public string UserId { get; set; } = "";
    public ApplicationUser? User { get; set; }

    public List<PracticeSession> Sessions { get; set; } = new();
}