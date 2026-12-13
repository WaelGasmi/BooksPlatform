using MediaLib.Shared.Dto;

namespace MediaLib.Api.Services;

public interface IUtilisateurService
{
    Task<IReadOnlyList<UtilisateurDto>> ListerAsync(CancellationToken ct = default);
    Task<UtilisateurDto> ModifierProfilAsync(string utilisateurId, ModifierProfilDto dto, CancellationToken ct = default);
    Task<UtilisateurDto> ChangerRoleAsync(string utilisateurId, string role, string utilisateurCourantId, CancellationToken ct = default);
    Task<UtilisateurDto> ChangerActivationAsync(string utilisateurId, bool estActif, string utilisateurCourantId, CancellationToken ct = default);
}
