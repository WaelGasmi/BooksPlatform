using System.Security.Claims;
using MediaLib.Api.Infrastructure;
using MediaLib.Api.Services;
using MediaLib.Shared;
using MediaLib.Shared.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MediaLib.Api.Controllers;

/// <summary>Gestion des utilisateurs réservée à l'administrateur.</summary>
[ApiController]
[Route("api/utilisateurs")]
[Produces("application/json")]
[Authorize]
public sealed class UtilisateursController(IUtilisateurService utilisateurService) : ControllerBase
{
    /// <summary>Liste tous les utilisateurs et leurs rôles.</summary>
    /// <response code="200">Utilisateurs renvoyés.</response>
    /// <response code="401">Non authentifié.</response>
    /// <response code="403">Réservé à l'administrateur.</response>
    [HttpGet]
    [Authorize(Policy = Politiques.EstAdmin)]
    [ProducesResponseType<IReadOnlyList<UtilisateurDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<IReadOnlyList<UtilisateurDto>>> Lister(CancellationToken ct) =>
        Ok(await utilisateurService.ListerAsync(ct));

    /// <summary>Modifie le profil de l'utilisateur connecté.</summary>
    /// <response code="200">Profil modifié.</response>
    /// <response code="400">Données invalides.</response>
    /// <response code="401">Non authentifié.</response>
    [HttpPut("moi")]
    [ProducesResponseType<UtilisateurDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<UtilisateurDto>> ModifierMonProfil(ModifierProfilDto dto, CancellationToken ct) =>
        Ok(await utilisateurService.ModifierProfilAsync(UtilisateurId(), dto, ct));

    /// <summary>Attribue un rôle unique à un utilisateur.</summary>
    /// <response code="200">Rôle modifié.</response>
    /// <response code="400">Rôle inconnu ou retrait de son propre rôle Admin.</response>
    /// <response code="401">Non authentifié.</response>
    /// <response code="403">Réservé à l'administrateur.</response>
    /// <response code="404">Utilisateur introuvable.</response>
    [HttpPut("{id}/role")]
    [Authorize(Policy = Politiques.EstAdmin)]
    [ProducesResponseType<UtilisateurDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UtilisateurDto>> ChangerRole(string id, ChangerRoleDto dto, CancellationToken ct) =>
        Ok(await utilisateurService.ChangerRoleAsync(id, dto.Role, UtilisateurId(), ct));

    /// <summary>Active ou désactive un compte utilisateur.</summary>
    /// <response code="200">Compte mis à jour.</response>
    /// <response code="400">Tentative de désactivation de son propre compte.</response>
    /// <response code="401">Non authentifié.</response>
    /// <response code="403">Réservé à l'administrateur.</response>
    /// <response code="404">Utilisateur introuvable.</response>
    [HttpPut("{id}/activation")]
    [Authorize(Policy = Politiques.EstAdmin)]
    [ProducesResponseType<UtilisateurDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UtilisateurDto>> ChangerActivation(string id, ChangerActivationDto dto, CancellationToken ct) =>
        Ok(await utilisateurService.ChangerActivationAsync(id, dto.EstActif, UtilisateurId(), ct));

    private string UtilisateurId() =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? throw new NonAutoriseException("Utilisateur non identifié.");
}
