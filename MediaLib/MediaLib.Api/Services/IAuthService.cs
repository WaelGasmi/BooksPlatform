using MediaLib.Shared.Dto;

namespace MediaLib.Api.Services;

public interface IAuthService
{
    Task<AuthResponseDto> InscrireAsync(InscriptionDto dto, CancellationToken ct = default);
    Task<AuthResponseDto> ConnecterAsync(ConnexionDto dto, CancellationToken ct = default);
    Task<AuthResponseDto> RafraichirAsync(string refreshToken, CancellationToken ct = default);
    Task DeconnecterAsync(string refreshToken, CancellationToken ct = default);
    Task<UtilisateurDto> ObtenirProfilAsync(string utilisateurId, CancellationToken ct = default);
}
