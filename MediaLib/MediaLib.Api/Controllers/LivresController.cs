using MediaLib.Api.Services;
using MediaLib.Shared;
using MediaLib.Shared.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MediaLib.Api.Controllers;

/// <summary>Catalogue des livres.</summary>
[ApiController]
[Route("api/livres")]
[Produces("application/json")]
public sealed class LivresController(ILivreService livreService) : ControllerBase
{
    /// <summary>Liste paginée des livres avec recherche, filtre et tri.</summary>
    /// <param name="recherche">Recherche sur le titre, l'auteur ou l'ISBN.</param>
    /// <param name="categorieId">Filtre par catégorie.</param>
    /// <param name="tri">Tri : titre, titre_desc, annee, annee_desc, auteur ou recent.</param>
    /// <param name="page">Numéro de page (à partir de 1).</param>
    /// <param name="pageSize">Taille de page (1 à 50).</param>
    /// <response code="200">Page de livres renvoyée.</response>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType<PageResult<LivreDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<PageResult<LivreDto>>> Rechercher(
        [FromQuery] string? recherche,
        [FromQuery] int? categorieId,
        [FromQuery] string? tri,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 12,
        CancellationToken ct = default)
        => Ok(await livreService.RechercherAsync(recherche, categorieId, tri, page, pageSize, ct));

    /// <summary>Détail d'un livre.</summary>
    /// <response code="200">Livre renvoyé.</response>
    /// <response code="404">Livre introuvable.</response>
    [HttpGet("{id:int}")]
    [AllowAnonymous]
    [ProducesResponseType<LivreDetailDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LivreDetailDto>> Obtenir(int id, CancellationToken ct) =>
        Ok(await livreService.ObtenirAsync(id, ct));

    /// <summary>Crée un livre.</summary>
    /// <response code="201">Livre créé ; l'en-tête Location pointe vers sa ressource.</response>
    /// <response code="400">Données invalides ou auteur/catégorie inexistant.</response>
    /// <response code="401">Non authentifié.</response>
    /// <response code="403">Rôle insuffisant.</response>
    /// <response code="409">ISBN déjà utilisé.</response>
    [HttpPost]
    [Authorize(Policy = Politiques.PeutGererCatalogue)]
    [ProducesResponseType<LivreDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<LivreDto>> Creer(LivreUpsertDto dto, CancellationToken ct)
    {
        var livre = await livreService.CreerAsync(dto, ct);
        return CreatedAtAction(nameof(Obtenir), new { id = livre.Id }, livre);
    }

    /// <summary>Modifie un livre.</summary>
    /// <response code="200">Livre modifié.</response>
    /// <response code="400">Données invalides ou nombre d'exemplaires incompatible avec les emprunts en cours.</response>
    /// <response code="401">Non authentifié.</response>
    /// <response code="403">Rôle insuffisant.</response>
    /// <response code="404">Livre introuvable.</response>
    /// <response code="409">ISBN déjà utilisé.</response>
    [HttpPut("{id:int}")]
    [Authorize(Policy = Politiques.PeutGererCatalogue)]
    [ProducesResponseType<LivreDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<LivreDto>> Modifier(int id, LivreUpsertDto dto, CancellationToken ct) =>
        Ok(await livreService.ModifierAsync(id, dto, ct));

    /// <summary>Supprime un livre sans historique d'emprunts.</summary>
    /// <response code="204">Livre supprimé.</response>
    /// <response code="401">Non authentifié.</response>
    /// <response code="403">Rôle insuffisant.</response>
    /// <response code="404">Livre introuvable.</response>
    /// <response code="409">Le livre possède un historique d'emprunts.</response>
    [HttpDelete("{id:int}")]
    [Authorize(Policy = Politiques.PeutGererCatalogue)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Supprimer(int id, CancellationToken ct)
    {
        await livreService.SupprimerAsync(id, ct);
        return NoContent();
    }
}
