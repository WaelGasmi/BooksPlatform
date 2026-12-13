using System.ComponentModel.DataAnnotations;
using MediaLib.Shared.Validation;

namespace MediaLib.Shared.Dto;

public class LivreDto
{
    public int Id { get; set; }
    public string Titre { get; set; } = string.Empty;
    public string ISBN { get; set; } = string.Empty;
    public string? Resume { get; set; }
    public int AnneePublication { get; set; }
    public int NombreExemplaires { get; set; }
    public int NombreDisponibles { get; set; }
    public string? CouvertureUrl { get; set; }
    public int AuteurId { get; set; }
    public string Auteur { get; set; } = string.Empty;
    public int CategorieId { get; set; }
    public string Categorie { get; set; } = string.Empty;
    public bool Disponible => NombreDisponibles > 0;
}

public sealed class LivreDetailDto : LivreDto
{
    public string? AuteurBiographie { get; set; }
    public int NombreEmpruntsEnCours { get; set; }
}

/// <summary>Données de création/modification d'un livre.</summary>
public sealed class LivreUpsertDto
{
    [Required(ErrorMessage = "Le titre est obligatoire.")]
    [StringLength(250, MinimumLength = 1)]
    public string Titre { get; set; } = string.Empty;

    [Required(ErrorMessage = "L'ISBN est obligatoire.")]
    [Isbn]
    public string ISBN { get; set; } = string.Empty;

    [StringLength(4000)]
    public string? Resume { get; set; }

    [Range(1, 2100, ErrorMessage = "L'année de publication doit être valide.")]
    public int AnneePublication { get; set; } = DateTime.UtcNow.Year;

    [Range(1, 10000, ErrorMessage = "Le nombre d'exemplaires doit être supérieur à zéro.")]
    public int NombreExemplaires { get; set; } = 1;

    [Url(ErrorMessage = "L'URL de la couverture n'est pas valide.")]
    public string? CouvertureUrl { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "L'auteur est obligatoire.")]
    public int AuteurId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "La catégorie est obligatoire.")]
    public int CategorieId { get; set; }
}
