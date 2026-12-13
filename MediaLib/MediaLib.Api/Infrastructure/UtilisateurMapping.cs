using MediaLib.Api.Models;
using MediaLib.Shared.Dto;

namespace MediaLib.Api.Infrastructure;

public static class UtilisateurMapping
{
    public static UtilisateurDto ToDto(this Utilisateur utilisateur, IEnumerable<string> roles) => new()
    {
        Id = utilisateur.Id,
        Email = utilisateur.Email ?? string.Empty,
        Nom = utilisateur.Nom,
        Prenom = utilisateur.Prenom,
        DateInscription = utilisateur.DateInscription,
        EstActif = utilisateur.EstActif,
        Roles = roles.ToList()
    };
}
