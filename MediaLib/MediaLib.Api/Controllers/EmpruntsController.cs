using System.Security.Claims;
using MediaLib.Api.Infrastructure;
using MediaLib.Api.Services;
using MediaLib.Shared;
using MediaLib.Shared.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MediaLib.Api.Controllers;

/// <summary>Emprunts et retours de livres.</summary>
[ApiController]
[Route("api/emprunts")]
[Produces("application/json")]
[Authorize]
public sealed class EmpruntsController(IEmpruntService empruntService) : ControllerBase
{
    /// <summary>Emprunte un livre pour l'utilisateur connecté (durée : 21 jours).</summary>
    /// <response code="201">Emprunt enregistré.</response>
    /// <response code="400">Plus de 5 emprunts en cours.</response>
    /// <response code="401">Non authentifié.</response>
    /// <response code="403">Compte désactivé.</response>
    /// <response code="404">Livre introuvable.</response>
    /// <response code="409">Aucun exemplaire disponible.</response>
    [HttpPost]
    [Authorize(Policy = Politiques.PeutEmprunter)]
    [ProducesResponseType<EmpruntDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<EmpruntDto>> Emprunter(EmprunterLivreDto dto, CancellationToken ct)
    {
        var emprunt = await empruntService.EmprunterAsync(UtilisateurId(), dto.LivreId, ct);
        return CreatedAtAction(nameof(MesEmprunts), null, emprunt);
    }

    /// <summary>Liste les emprunts de l'utilisateur connecté (en cours et historique).</summary>
    /// <response code="200">Emprunts renvoyés.</response>
    /// <response code="401">Non authentifié.</response>
    [HttpGet("moi")]
    [Authorize(Policy = Politiques.PeutEmprunter)]
    [ProducesResponseType<IReadOnlyList<EmpruntDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IReadOnlyList<EmpruntDto>>> MesEmprunts(CancellationToken ct) =>
        Ok(await empruntService.ObtenirMesEmpruntsAsync(UtilisateurId(), ct));

    /// <summary>Enregistre le retour d'un emprunt.</summary>
    /// <param name="id">Identifiant de l'emprunt.</param>
    /// <response code="200">Retour enregistré.</response>
    /// <response code="401">Non authentifié.</response>
    /// <response code="403">Rôle insuffisant.</response>
    /// <response code="404">Emprunt introuvable.</response>
    /// <response code="409">Livre déjà retourné.</response>
    [HttpPost("{id:int}/retour")]
    [Authorize(Policy = Politiques.PeutGererCatalogue)]
    [ProducesResponseType<EmpruntDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<EmpruntDto>> Retour(int id, CancellationToken ct) =>
        Ok(await empruntService.EnregistrerRetourAsync(id, UtilisateurId(), estStaff: true, ct));

    /// <summary>Liste tous les emprunts, avec filtre optionnel sur les retards.</summary>
    /// <param name="enRetard">Si vrai, ne renvoie que les emprunts en retard.</param>
    /// <param name="utilisateurId">Filtre optionnel par utilisateur.</param>
    /// <response code="200">Emprunts renvoyés.</response>
    /// <response code="401">Non authentifié.</response>
    /// <response code="403">Rôle insuffisant.</response>
    [HttpGet]
    [Authorize(Policy = Politiques.PeutGererCatalogue)]
    [ProducesResponseType<IReadOnlyList<EmpruntDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<IReadOnlyList<EmpruntDto>>> Tous(
        [FromQuery] bool? enRetard,
        [FromQuery] string? utilisateurId,
        CancellationToken ct)
        => Ok(await empruntService.ObtenirTousAsync(enRetard, utilisateurId, ct));

    private string UtilisateurId() =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? throw new NonAutoriseException("Utilisateur non identifié.");
}
