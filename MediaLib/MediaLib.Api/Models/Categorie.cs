namespace MediaLib.Api.Models;

public sealed class Categorie
{
    public int Id { get; set; }
    public string Libelle { get; set; } = string.Empty;

    public ICollection<Livre> Livres { get; set; } = [];
}
