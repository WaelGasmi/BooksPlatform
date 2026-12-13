using System.Security.Claims;
using MediaLib.Api.Infrastructure;
using MediaLib.Api.Services;
using MediaLib.Shared.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace MediaLib.Api.Controllers;

/// <summary>Inscription, connexion et gestion des jetons.</summary>
[ApiController]
[Route("api/auth")]
[Produces("application/json")]
[EnableRateLimiting("auth")]
public sealed class AuthController(IAuthService authService) : ControllerBase
{
    /// <summary>Crée un compte membre.</summary>
    /// <response code="201">Compte créé, jetons renvoyés.</response>
    /// <response code="400">Données invalides ou mot de passe trop faible.</response>
    /// <response code="409">Un compte existe déjà avec cette adresse e-mail.</response>
    [HttpPost("inscription")]
    [AllowAnonymous]
    [ProducesResponseType<AuthResponseDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AuthResponseDto>> Inscrire(InscriptionDto dto, CancellationToken ct)
    {
        var reponse = await authService.InscrireAsync(dto, ct);
        return CreatedAtAction(nameof(Moi), null, reponse);
    }

    /// <summary>Vérifie les identifiants et renvoie un access token (15 min) et un refresh token.</summary>
    /// <response code="200">Connexion réussie.</response>
    /// <response code="401">Identifiants incorrects.</response>
    /// <response code="403">Compte désactivé ou verrouillé.</response>
    [HttpPost("connexion")]
    [AllowAnonymous]
    [ProducesResponseType<AuthResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<AuthResponseDto>> Connecter(ConnexionDto dto, CancellationToken ct) =>
        Ok(await authService.ConnecterAsync(dto, ct));

    /// <summary>Renouvelle l'access token à partir d'un refresh token valide.</summary>
    /// <response code="200">Nouveaux jetons émis ; l'ancien refresh token est révoqué.</response>
    /// <response code="401">Refresh token invalide ou expiré.</response>
    [HttpPost("refresh")]
    [AllowAnonymous]
    [ProducesResponseType<AuthResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthResponseDto>> Rafraichir(RafraichirTokenDto dto, CancellationToken ct) =>
        Ok(await authService.RafraichirAsync(dto.RefreshToken, ct));

    /// <summary>Révoque le refresh token fourni.</summary>
    /// <response code="204">Déconnexion effectuée.</response>
    [HttpPost("deconnexion")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Deconnecter(RafraichirTokenDto dto, CancellationToken ct)
    {
        await authService.DeconnecterAsync(dto.RefreshToken, ct);
        return NoContent();
    }

    /// <summary>Renvoie le profil de l'utilisateur connecté.</summary>
    /// <response code="200">Profil renvoyé.</response>
    /// <response code="401">Jeton absent ou invalide.</response>
    [HttpGet("moi")]
    [Authorize]
    [ProducesResponseType<UtilisateurDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<UtilisateurDto>> Moi(CancellationToken ct)
    {
        var id = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new NonAutoriseException("Utilisateur non identifié.");
        return Ok(await authService.ObtenirProfilAsync(id, ct));
    }
}
