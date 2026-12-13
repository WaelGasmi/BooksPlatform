namespace MediaLib.Shared.Dto;

public sealed class EmpruntDto
{
    public int Id { get; set; }
    public int LivreId { get; set; }
    public string LivreTitre { get; set; } = string.Empty;
    public string? LivreCouvertureUrl { get; set; }
    public string UtilisateurId { get; set; } = string.Empty;
    public string UtilisateurEmail { get; set; } = string.Empty;
    public string UtilisateurNomComplet { get; set; } = string.Empty;
    public DateTime DateEmprunt { get; set; }
    public DateTime DateRetourPrevue { get; set; }
    public DateTime? DateRetourEffective { get; set; }
    public bool EstEnCours => DateRetourEffective is null;
    public bool EnRetard => EstEnCours && DateRetourPrevue < DateTime.UtcNow;
    public int JoursRestants => EstEnCours ? (int)Math.Ceiling((DateRetourPrevue - DateTime.UtcNow).TotalDays) : 0;
}

public sealed class EmprunterLivreDto
{
    public int LivreId { get; set; }
}
