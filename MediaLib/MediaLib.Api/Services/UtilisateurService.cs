using MediaLib.Api.Infrastructure;
using MediaLib.Api.Models;
using MediaLib.Shared;
using MediaLib.Shared.Dto;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace MediaLib.Api.Services;

public sealed class UtilisateurService(UserManager<Utilisateur> userManager) : IUtilisateurService
{
    public async Task<IReadOnlyList<UtilisateurDto>> ListerAsync(CancellationToken ct = default)
    {
        var utilisateurs = await userManager.Users.AsNoTracking()
            .OrderBy(u => u.Nom).ThenBy(u => u.Prenom).ToListAsync(ct);

        var resultat = new List<UtilisateurDto>(utilisateurs.Count);
        foreach (var utilisateur in utilisateurs)
            resultat.Add(utilisateur.ToDto(await userManager.GetRolesAsync(utilisateur)));

        return resultat;
    }

    public async Task<UtilisateurDto> ModifierProfilAsync(string utilisateurId, ModifierProfilDto dto, CancellationToken ct = default)
    {
        var utilisateur = await userManager.FindByIdAsync(utilisateurId)
            ?? throw new RessourceIntrouvableException("Utilisateur introuvable.");

        utilisateur.Nom = dto.Nom.Trim();
        utilisateur.Prenom = dto.Prenom.Trim();
        var resultat = await userManager.UpdateAsync(utilisateur);
        if (!resultat.Succeeded)
            throw new RegleMetierException(string.Join(" ", resultat.Errors.Select(e => e.Description)));

        return utilisateur.ToDto(await userManager.GetRolesAsync(utilisateur));
    }

    public async Task<UtilisateurDto> ChangerRoleAsync(string utilisateurId, string role, string utilisateurCourantId, CancellationToken ct = default)
    {
        if (!Roles.Tous.Contains(role))
            throw new RegleMetierException("Rôle inconnu.");

        var utilisateur = await userManager.FindByIdAsync(utilisateurId)
            ?? throw new RessourceIntrouvableException("Utilisateur introuvable.");

        if (utilisateur.Id == utilisateurCourantId && role != Roles.Admin)
            throw new RegleMetierException("Vous ne pouvez pas retirer votre propre rôle Admin.");

        var rolesActuels = await userManager.GetRolesAsync(utilisateur);
        var retrait = await userManager.RemoveFromRolesAsync(utilisateur, rolesActuels);
        if (!retrait.Succeeded)
            throw new RegleMetierException(string.Join(" ", retrait.Errors.Select(e => e.Description)));

        var ajout = await userManager.AddToRoleAsync(utilisateur, role);
        if (!ajout.Succeeded)
            throw new RegleMetierException(string.Join(" ", ajout.Errors.Select(e => e.Description)));

        return utilisateur.ToDto(await userManager.GetRolesAsync(utilisateur));
    }

    public async Task<UtilisateurDto> ChangerActivationAsync(string utilisateurId, bool estActif, string utilisateurCourantId, CancellationToken ct = default)
    {
        var utilisateur = await userManager.FindByIdAsync(utilisateurId)
            ?? throw new RessourceIntrouvableException("Utilisateur introuvable.");

        if (utilisateur.Id == utilisateurCourantId && !estActif)
            throw new RegleMetierException("Vous ne pouvez pas désactiver votre propre compte.");

        utilisateur.EstActif = estActif;
        var resultat = await userManager.UpdateAsync(utilisateur);
        if (!resultat.Succeeded)
            throw new RegleMetierException(string.Join(" ", resultat.Errors.Select(e => e.Description)));

        return utilisateur.ToDto(await userManager.GetRolesAsync(utilisateur));
    }
}
