using MediaLib.Shared.Dto;

namespace MediaLib.Api.Services;

public interface IEmpruntService
{
    Task<EmpruntDto> EmprunterAsync(string utilisateurId, int livreId, CancellationToken ct = default);
    Task<IReadOnlyList<EmpruntDto>> ObtenirMesEmpruntsAsync(string utilisateurId, CancellationToken ct = default);
    Task<IReadOnlyList<EmpruntDto>> ObtenirTousAsync(bool? enRetard, string? utilisateurId, CancellationToken ct = default);
    Task<EmpruntDto> EnregistrerRetourAsync(int empruntId, string utilisateurId, bool estStaff, CancellationToken ct = default);
}
