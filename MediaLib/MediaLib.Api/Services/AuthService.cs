using MediaLib.Api.Infrastructure;
using MediaLib.Api.Models;
using MediaLib.Shared;
using MediaLib.Shared.Dto;
using Microsoft.AspNetCore.Identity;

namespace MediaLib.Api.Services;

public sealed class AuthService(
    UserManager<Utilisateur> userManager,
    SignInManager<Utilisateur> signInManager,
    TokenService tokenService) : IAuthService
{
    public async Task<AuthResponseDto> InscrireAsync(InscriptionDto dto, CancellationToken ct = default)
    {
        var email = dto.Email.Trim();
        if (await userManager.FindByEmailAsync(email) is not null)
            throw new ConflitException("Un compte avec cette adresse e-mail existe déjà.");

        var utilisateur = new Utilisateur
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            Nom = dto.Nom.Trim(),
            Prenom = dto.Prenom.Trim(),
            DateInscription = DateTime.UtcNow,
            EstActif = true
        };

        var resultat = await userManager.CreateAsync(utilisateur, dto.MotDePasse);
        if (!resultat.Succeeded)
            throw new RegleMetierException(string.Join(" ", resultat.Errors.Select(e => e.Description)));

        var role = await userManager.AddToRoleAsync(utilisateur, Roles.Membre);
        if (!role.Succeeded)
            throw new RegleMetierException(string.Join(" ", role.Errors.Select(e => e.Description)));

        return await tokenService.CreerReponseAsync(utilisateur, ct);
    }

    public async Task<AuthResponseDto> ConnecterAsync(ConnexionDto dto, CancellationToken ct = default)
    {
        var utilisateur = await userManager.FindByEmailAsync(dto.Email.Trim());
        if (utilisateur is null)
            throw new NonAutoriseException("Adresse e-mail ou mot de passe incorrect.");
        if (!utilisateur.EstActif)
            throw new AccesRefuseException("Ce compte a été désactivé.");

        var resultat = await signInManager.CheckPasswordSignInAsync(utilisateur, dto.MotDePasse, lockoutOnFailure: true);
        if (resultat.IsLockedOut)
            throw new AccesRefuseException("Compte verrouillé après 5 échecs. Réessayez dans 15 minutes.");
        if (!resultat.Succeeded)
            throw new NonAutoriseException("Adresse e-mail ou mot de passe incorrect.");

        await userManager.ResetAccessFailedCountAsync(utilisateur);
        return await tokenService.CreerReponseAsync(utilisateur, ct);
    }

    public async Task<AuthResponseDto> RafraichirAsync(string refreshToken, CancellationToken ct = default)
    {
        var (utilisateur, jeton) = await tokenService.ValiderRefreshTokenAsync(refreshToken, ct);
        if (!utilisateur.EstActif)
            throw new AccesRefuseException("Ce compte a été désactivé.");

        jeton.RevoqueLe = DateTime.UtcNow;
        return await tokenService.CreerReponseAsync(utilisateur, ct);
    }

    public Task DeconnecterAsync(string refreshToken, CancellationToken ct = default) =>
        tokenService.RevoquerAsync(refreshToken, ct);

    public async Task<UtilisateurDto> ObtenirProfilAsync(string utilisateurId, CancellationToken ct = default)
    {
        var utilisateur = await userManager.FindByIdAsync(utilisateurId)
            ?? throw new RessourceIntrouvableException("Utilisateur introuvable.");
        var roles = await userManager.GetRolesAsync(utilisateur);
        return utilisateur.ToDto(roles);
    }
}
