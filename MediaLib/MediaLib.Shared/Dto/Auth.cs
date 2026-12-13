using System.ComponentModel.DataAnnotations;

namespace MediaLib.Shared.Dto;

public sealed class InscriptionDto
{
    [Required(ErrorMessage = "L'adresse e-mail est obligatoire.")]
    [EmailAddress(ErrorMessage = "L'adresse e-mail n'est pas valide.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le mot de passe est obligatoire.")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Le mot de passe doit contenir au moins 8 caractères.")]
    [RegularExpression(@"^(?=.*[A-Z])(?=.*\d).+$", ErrorMessage = "Le mot de passe doit contenir au moins une majuscule et un chiffre.")]
    public string MotDePasse { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le prénom est obligatoire.")]
    [StringLength(120)]
    public string Prenom { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le nom est obligatoire.")]
    [StringLength(120)]
    public string Nom { get; set; } = string.Empty;
}

public sealed class ConnexionDto
{
    [Required(ErrorMessage = "L'adresse e-mail est obligatoire.")]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le mot de passe est obligatoire.")]
    public string MotDePasse { get; set; } = string.Empty;
}

public sealed class RafraichirTokenDto
{
    [Required]
    public string RefreshToken { get; set; } = string.Empty;
}

public sealed class AuthResponseDto
{
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public DateTime ExpireLe { get; set; }
    public UtilisateurDto Utilisateur { get; set; } = new();
}

public sealed class UtilisateurDto
{
    public string Id { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Nom { get; set; } = string.Empty;
    public string Prenom { get; set; } = string.Empty;
    public DateTime DateInscription { get; set; }
    public bool EstActif { get; set; }
    public IReadOnlyList<string> Roles { get; set; } = [];
    public string NomComplet => $"{Prenom} {Nom}".Trim();
}
