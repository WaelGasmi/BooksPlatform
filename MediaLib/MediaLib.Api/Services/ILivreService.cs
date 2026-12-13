using MediaLib.Shared.Dto;

namespace MediaLib.Api.Services;

public interface ILivreService
{
    Task<PageResult<LivreDto>> RechercherAsync(string? recherche, int? categorieId, string? tri, int page, int pageSize, CancellationToken ct = default);
    Task<LivreDetailDto> ObtenirAsync(int id, CancellationToken ct = default);
    Task<LivreDto> CreerAsync(LivreUpsertDto dto, CancellationToken ct = default);
    Task<LivreDto> ModifierAsync(int id, LivreUpsertDto dto, CancellationToken ct = default);
    Task SupprimerAsync(int id, CancellationToken ct = default);
}
