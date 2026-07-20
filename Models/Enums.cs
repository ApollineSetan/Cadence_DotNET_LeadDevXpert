using System.ComponentModel.DataAnnotations;

namespace MusicoSaaS.Models;

public enum Instrument
{
    [Display(Name = "Piano")]
    Piano,

    [Display(Name = "Guitare")]
    Guitare,

    [Display(Name = "Chant")]
    Chant,

    [Display(Name = "Basse")]
    Basse
}

public enum PieceType
{
    [Display(Name = "Morceau (répertoire)")]
    Morceau,

    [Display(Name = "Gamme / Exercice")]
    Gamme,

    [Display(Name = "Improvisation")]
    Improvisation
}

public enum PieceStatus
{
    [Display(Name = "À découvrir")]
    ADecouvrir,

    [Display(Name = "En cours")]
    EnCours,

    [Display(Name = "Maîtrisé")]
    Maitrise
}