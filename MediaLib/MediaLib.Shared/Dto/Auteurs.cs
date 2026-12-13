using System.ComponentModel.DataAnnotations;

namespace MediaLib.Shared.Dto;

public sealed class AuteurDto
{
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string Prenom { get; set; } = string.Empty;
    public string? Biographie { get; set; }
    public int NombreLivres { get; set; }
    public string NomComplet => $"{Prenom} {Nom}".Trim();
}

public sealed class AuteurUpsertDto
{
    [Required(ErrorMessage = "Le nom est obligatoire.")]
    [StringLength(120)]
    public string Nom { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le prénom est obligatoire.")]
    [StringLength(120)]
    public string Prenom { get; set; } = string.Empty;

    [StringLength(3000)]
    public string? Biographie { get; set; }
}

public sealed class CategorieDto
{
    public int Id { get; set; }
    public string Libelle { get; set; } = string.Empty;
    public int NombreLivres { get; set; }
}

public sealed class CategorieUpsertDto
{
    [Required(ErrorMessage = "Le libellé est obligatoire.")]
    [StringLength(120)]
    public string Libelle { get; set; } = string.Empty;
}
