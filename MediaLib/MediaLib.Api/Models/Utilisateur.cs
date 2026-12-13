using Microsoft.AspNetCore.Identity;

namespace MediaLib.Api.Models;

/// <summary>Utilisateur de l'application, étendu avec les informations du profil.</summary>
public sealed class Utilisateur : IdentityUser
{
    public string Nom { get; set; } = string.Empty;
    public string Prenom { get; set; } = string.Empty;
    public DateTime DateInscription { get; set; } = DateTime.UtcNow;
    public bool EstActif { get; set; } = true;

    public ICollection<Emprunt> Emprunts { get; set; } = [];
    public ICollection<RefreshToken> RefreshTokens { get; set; } = [];
}
