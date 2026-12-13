namespace MediaLib.Api.Models;

/// <summary>Jeton de rafraîchissement. Seul le hash du jeton est stocké.</summary>
public sealed class RefreshToken
{
    public int Id { get; set; }
    public string TokenHash { get; set; } = string.Empty;
    public string UtilisateurId { get; set; } = string.Empty;
    public Utilisateur Utilisateur { get; set; } = null!;
    public DateTime CreeLe { get; set; } = DateTime.UtcNow;
    public DateTime ExpireLe { get; set; }
    public DateTime? RevoqueLe { get; set; }
    public bool EstRevoque => RevoqueLe is not null;
}
