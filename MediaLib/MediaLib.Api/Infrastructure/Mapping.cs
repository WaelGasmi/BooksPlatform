using MediaLib.Api.Models;
using MediaLib.Shared.Dto;

namespace MediaLib.Api.Infrastructure;

public static class Mapping
{
    public static LivreDto ToDto(this Livre livre) => new()
    {
        Id = livre.Id,
        Titre = livre.Titre,
        ISBN = livre.ISBN,
        Resume = livre.Resume,
        AnneePublication = livre.AnneePublication,
        NombreExemplaires = livre.NombreExemplaires,
        NombreDisponibles = livre.NombreDisponibles,
        CouvertureUrl = livre.CouvertureUrl,
        AuteurId = livre.AuteurId,
        Auteur = $"{livre.Auteur.Prenom} {livre.Auteur.Nom}".Trim(),
        CategorieId = livre.CategorieId,
        Categorie = livre.Categorie.Libelle
    };

    public static LivreDetailDto ToDetailDto(this Livre livre, int empruntsEnCours) => new()
    {
        Id = livre.Id,
        Titre = livre.Titre,
        ISBN = livre.ISBN,
        Resume = livre.Resume,
        AnneePublication = livre.AnneePublication,
        NombreExemplaires = livre.NombreExemplaires,
        NombreDisponibles = livre.NombreDisponibles,
        CouvertureUrl = livre.CouvertureUrl,
        AuteurId = livre.AuteurId,
        Auteur = $"{livre.Auteur.Prenom} {livre.Auteur.Nom}".Trim(),
        AuteurBiographie = livre.Auteur.Biographie,
        CategorieId = livre.CategorieId,
        Categorie = livre.Categorie.Libelle,
        NombreEmpruntsEnCours = empruntsEnCours
    };

    public static AuteurDto ToDto(this Auteur auteur) => new()
    {
        Id = auteur.Id,
        Nom = auteur.Nom,
        Prenom = auteur.Prenom,
        Biographie = auteur.Biographie,
        NombreLivres = auteur.Livres.Count
    };

    public static CategorieDto ToDto(this Categorie categorie) => new()
    {
        Id = categorie.Id,
        Libelle = categorie.Libelle,
        NombreLivres = categorie.Livres.Count
    };

    public static EmpruntDto ToDto(this Emprunt emprunt) => new()
    {
        Id = emprunt.Id,
        LivreId = emprunt.LivreId,
        LivreTitre = emprunt.Livre.Titre,
        LivreCouvertureUrl = emprunt.Livre.CouvertureUrl,
        UtilisateurId = emprunt.UtilisateurId,
        UtilisateurEmail = emprunt.Utilisateur.Email ?? string.Empty,
        UtilisateurNomComplet = $"{emprunt.Utilisateur.Prenom} {emprunt.Utilisateur.Nom}".Trim(),
        DateEmprunt = emprunt.DateEmprunt,
        DateRetourPrevue = emprunt.DateRetourPrevue,
        DateRetourEffective = emprunt.DateRetourEffective
    };
}
