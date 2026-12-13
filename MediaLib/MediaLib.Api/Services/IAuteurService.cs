using MediaLib.Shared.Dto;

namespace MediaLib.Api.Services;

public interface IAuteurService
{
    Task<IReadOnlyList<AuteurDto>> ListerAsync(CancellationToken ct = default);
    Task<AuteurDto> ObtenirAsync(int id, CancellationToken ct = default);
    Task<AuteurDto> CreerAsync(AuteurUpsertDto dto, CancellationToken ct = default);
    Task<AuteurDto> ModifierAsync(int id, AuteurUpsertDto dto, CancellationToken ct = default);
    Task SupprimerAsync(int id, CancellationToken ct = default);
}

public interface ICategorieService
{
    Task<IReadOnlyList<CategorieDto>> ListerAsync(CancellationToken ct = default);
    Task<CategorieDto> ObtenirAsync(int id, CancellationToken ct = default);
    Task<CategorieDto> CreerAsync(CategorieUpsertDto dto, CancellationToken ct = default);
    Task<CategorieDto> ModifierAsync(int id, CategorieUpsertDto dto, CancellationToken ct = default);
    Task SupprimerAsync(int id, CancellationToken ct = default);
}
