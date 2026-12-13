namespace MediaLib.Api.Models;

public sealed class Emprunt
{
    public int Id { get; set; }

    public int LivreId { get; set; }
    public Livre Livre { get; set; } = null!;

    public string UtilisateurId { get; set; } = string.Empty;
    public Utilisateur Utilisateur { get; set; } = null!;

    public DateTime DateEmprunt { get; set; } = DateTime.UtcNow;
    public DateTime DateRetourPrevue { get; set; }
    public DateTime? DateRetourEffective { get; set; }
}
