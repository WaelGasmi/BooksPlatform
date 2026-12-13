using MediaLib.Api.Services;
using MediaLib.Shared;
using MediaLib.Shared.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MediaLib.Api.Controllers;

/// <summary>Gestion des auteurs.</summary>
[ApiController]
[Route("api/auteurs")]
[Produces("application/json")]
public sealed class AuteursController(IAuteurService auteurService) : ControllerBase
{
    /// <summary>Liste tous les auteurs.</summary>
    /// <response code="200">Liste renvoyée.</response>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType<IReadOnlyList<AuteurDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<AuteurDto>>> Lister(CancellationToken ct) =>
        Ok(await auteurService.ListerAsync(ct));

    /// <summary>Détail d'un auteur.</summary>
    /// <response code="200">Auteur renvoyé.</response>
    /// <response code="404">Auteur introuvable.</response>
    [HttpGet("{id:int}")]
    [AllowAnonymous]
    [ProducesResponseType<AuteurDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AuteurDto>> Obtenir(int id, CancellationToken ct) =>
        Ok(await auteurService.ObtenirAsync(id, ct));

    /// <summary>Crée un auteur.</summary>
    /// <response code="201">Auteur créé.</response>
    /// <response code="400">Données invalides.</response>
    /// <response code="401">Non authentifié.</response>
    /// <response code="403">Rôle insuffisant.</response>
    [HttpPost]
    [Authorize(Policy = Politiques.PeutGererCatalogue)]
    [ProducesResponseType<AuteurDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<AuteurDto>> Creer(AuteurUpsertDto dto, CancellationToken ct)
    {
        var auteur = await auteurService.CreerAsync(dto, ct);
        return CreatedAtAction(nameof(Obtenir), new { id = auteur.Id }, auteur);
    }

    /// <summary>Modifie un auteur.</summary>
    /// <response code="200">Auteur modifié.</response>
    /// <response code="400">Données invalides.</response>
    /// <response code="401">Non authentifié.</response>
    /// <response code="403">Rôle insuffisant.</response>
    /// <response code="404">Auteur introuvable.</response>
    [HttpPut("{id:int}")]
    [Authorize(Policy = Politiques.PeutGererCatalogue)]
    [ProducesResponseType<AuteurDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AuteurDto>> Modifier(int id, AuteurUpsertDto dto, CancellationToken ct) =>
        Ok(await auteurService.ModifierAsync(id, dto, ct));

    /// <summary>Supprime un auteur non lié à un livre.</summary>
    /// <response code="204">Auteur supprimé.</response>
    /// <response code="401">Non authentifié.</response>
    /// <response code="403">Rôle insuffisant.</response>
    /// <response code="404">Auteur introuvable.</response>
    /// <response code="409">Auteur lié à au moins un livre.</response>
    [HttpDelete("{id:int}")]
    [Authorize(Policy = Politiques.PeutGererCatalogue)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Supprimer(int id, CancellationToken ct)
    {
        await auteurService.SupprimerAsync(id, ct);
        return NoContent();
    }
}

/// <summary>Gestion des catégories.</summary>
[ApiController]
[Route("api/categories")]
[Produces("application/json")]
public sealed class CategoriesController(ICategorieService categorieService) : ControllerBase
{
    /// <summary>Liste toutes les catégories.</summary>
    /// <response code="200">Liste renvoyée.</response>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType<IReadOnlyList<CategorieDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CategorieDto>>> Lister(CancellationToken ct) =>
        Ok(await categorieService.ListerAsync(ct));

    /// <summary>Détail d'une catégorie.</summary>
    /// <response code="200">Catégorie renvoyée.</response>
    /// <response code="404">Catégorie introuvable.</response>
    [HttpGet("{id:int}")]
    [AllowAnonymous]
    [ProducesResponseType<CategorieDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CategorieDto>> Obtenir(int id, CancellationToken ct) =>
        Ok(await categorieService.ObtenirAsync(id, ct));

    /// <summary>Crée une catégorie.</summary>
    /// <response code="201">Catégorie créée.</response>
    /// <response code="400">Données invalides.</response>
    /// <response code="401">Non authentifié.</response>
    /// <response code="403">Rôle insuffisant.</response>
    /// <response code="409">Catégorie déjà existante.</response>
    [HttpPost]
    [Authorize(Policy = Politiques.PeutGererCatalogue)]
    [ProducesResponseType<CategorieDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CategorieDto>> Creer(CategorieUpsertDto dto, CancellationToken ct)
    {
        var categorie = await categorieService.CreerAsync(dto, ct);
        return CreatedAtAction(nameof(Obtenir), new { id = categorie.Id }, categorie);
    }

    /// <summary>Modifie une catégorie.</summary>
    /// <response code="200">Catégorie modifiée.</response>
    /// <response code="400">Données invalides.</response>
    /// <response code="401">Non authentifié.</response>
    /// <response code="403">Rôle insuffisant.</response>
    /// <response code="404">Catégorie introuvable.</response>
    /// <response code="409">Catégorie déjà existante.</response>
    [HttpPut("{id:int}")]
    [Authorize(Policy = Politiques.PeutGererCatalogue)]
    [ProducesResponseType<CategorieDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CategorieDto>> Modifier(int id, CategorieUpsertDto dto, CancellationToken ct) =>
        Ok(await categorieService.ModifierAsync(id, dto, ct));

    /// <summary>Supprime une catégorie non liée à un livre.</summary>
    /// <response code="204">Catégorie supprimée.</response>
    /// <response code="401">Non authentifié.</response>
    /// <response code="403">Rôle insuffisant.</response>
    /// <response code="404">Catégorie introuvable.</response>
    /// <response code="409">Catégorie liée à au moins un livre.</response>
    [HttpDelete("{id:int}")]
    [Authorize(Policy = Politiques.PeutGererCatalogue)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Supprimer(int id, CancellationToken ct)
    {
        await categorieService.SupprimerAsync(id, ct);
        return NoContent();
    }
}
