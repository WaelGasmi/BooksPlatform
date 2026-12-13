using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using MediaLib.Shared.Dto;

namespace MediaLib.Web.Client.Services;

/// <summary>Client HTTP de l'API : ajoute le JWT et rafraîchit automatiquement la session.</summary>
public sealed class ApiClient(
    HttpClient http,
    TokenStore tokenStore,
    JwtAuthenticationStateProvider authProvider)
{
    private readonly SemaphoreSlim _verrouRefresh = new(1, 1);

    public async Task<PageResult<LivreDto>> ObtenirLivresAsync(string? recherche = null, int? categorieId = null,
        string? tri = null, int page = 1, int pageSize = 12)
    {
        var url = $"api/livres?page={page}&pageSize={pageSize}";
        if (!string.IsNullOrWhiteSpace(recherche)) url += $"&recherche={Uri.EscapeDataString(recherche)}";
        if (categorieId is > 0) url += $"&categorieId={categorieId}";
        if (!string.IsNullOrWhiteSpace(tri)) url += $"&tri={Uri.EscapeDataString(tri)}";

        return await LireAsync<PageResult<LivreDto>>(await EnvoyerAsync(HttpMethod.Get, url));
    }

    public async Task<LivreDetailDto> ObtenirLivreAsync(int id) =>
        await LireAsync<LivreDetailDto>(await EnvoyerAsync(HttpMethod.Get, $"api/livres/{id}"));

    public async Task<LivreDto> CreerLivreAsync(LivreUpsertDto dto) =>
        await LireAsync<LivreDto>(await EnvoyerAsync(HttpMethod.Post, "api/livres", dto));

    public async Task<LivreDto> ModifierLivreAsync(int id, LivreUpsertDto dto) =>
        await LireAsync<LivreDto>(await EnvoyerAsync(HttpMethod.Put, $"api/livres/{id}", dto));

    public async Task SupprimerLivreAsync(int id)
    {
        using var reponse = await EnvoyerAsync(HttpMethod.Delete, $"api/livres/{id}");
        await VerifierAsync(reponse);
    }

    public async Task<IReadOnlyList<AuteurDto>> ObtenirAuteursAsync() =>
        await LireAsync<IReadOnlyList<AuteurDto>>(await EnvoyerAsync(HttpMethod.Get, "api/auteurs"));

    public async Task<AuteurDto> CreerAuteurAsync(AuteurUpsertDto dto) =>
        await LireAsync<AuteurDto>(await EnvoyerAsync(HttpMethod.Post, "api/auteurs", dto));

    public async Task<AuteurDto> ModifierAuteurAsync(int id, AuteurUpsertDto dto) =>
        await LireAsync<AuteurDto>(await EnvoyerAsync(HttpMethod.Put, $"api/auteurs/{id}", dto));

    public async Task SupprimerAuteurAsync(int id)
    {
        using var reponse = await EnvoyerAsync(HttpMethod.Delete, $"api/auteurs/{id}");
        await VerifierAsync(reponse);
    }

    public async Task<IReadOnlyList<CategorieDto>> ObtenirCategoriesAsync() =>
        await LireAsync<IReadOnlyList<CategorieDto>>(await EnvoyerAsync(HttpMethod.Get, "api/categories"));

    public async Task<CategorieDto> CreerCategorieAsync(CategorieUpsertDto dto) =>
        await LireAsync<CategorieDto>(await EnvoyerAsync(HttpMethod.Post, "api/categories", dto));

    public async Task<CategorieDto> ModifierCategorieAsync(int id, CategorieUpsertDto dto) =>
        await LireAsync<CategorieDto>(await EnvoyerAsync(HttpMethod.Put, $"api/categories/{id}", dto));

    public async Task SupprimerCategorieAsync(int id)
    {
        using var reponse = await EnvoyerAsync(HttpMethod.Delete, $"api/categories/{id}");
        await VerifierAsync(reponse);
    }

    public async Task<EmpruntDto> EmprunterAsync(int livreId) =>
        await LireAsync<EmpruntDto>(await EnvoyerAsync(HttpMethod.Post, "api/emprunts", new EmprunterLivreDto { LivreId = livreId }));

    public async Task<IReadOnlyList<EmpruntDto>> ObtenirMesEmpruntsAsync() =>
        await LireAsync<IReadOnlyList<EmpruntDto>>(await EnvoyerAsync(HttpMethod.Get, "api/emprunts/moi"));

    public async Task<IReadOnlyList<EmpruntDto>> ObtenirTousEmpruntsAsync(bool? enRetard = null)
    {
        var url = "api/emprunts";
        if (enRetard is not null) url += enRetard.Value ? "?enRetard=true" : "?enRetard=false";
        return await LireAsync<IReadOnlyList<EmpruntDto>>(await EnvoyerAsync(HttpMethod.Get, url));
    }

    public async Task<EmpruntDto> EnregistrerRetourAsync(int id) =>
        await LireAsync<EmpruntDto>(await EnvoyerAsync(HttpMethod.Post, $"api/emprunts/{id}/retour"));

    public async Task<AuthResponseDto> InscrireAsync(InscriptionDto dto)
    {
        var auth = await LireAsync<AuthResponseDto>(await EnvoyerAsync(HttpMethod.Post, "api/auth/inscription", dto));
        await tokenStore.SauvegarderAsync(auth);
        await authProvider.RafraichirAsync();
        return auth;
    }

    public async Task<AuthResponseDto> ConnecterAsync(ConnexionDto dto)
    {
        var auth = await LireAsync<AuthResponseDto>(await EnvoyerAsync(HttpMethod.Post, "api/auth/connexion", dto));
        await tokenStore.SauvegarderAsync(auth);
        await authProvider.RafraichirAsync();
        return auth;
    }

    public async Task DeconnecterAsync()
    {
        var refresh = await tokenStore.GetRefreshTokenAsync();
        if (!string.IsNullOrWhiteSpace(refresh))
        {
            try
            {
                await http.PostAsJsonAsync("api/auth/deconnexion", new RafraichirTokenDto { RefreshToken = refresh });
            }
            catch (HttpRequestException)
            {
                // La déconnexion locale reste valable même si l'API est indisponible.
            }
        }

        await tokenStore.EffacerAsync();
        authProvider.Deconnecter();
    }

    public async Task<UtilisateurDto> ObtenirMonProfilAsync() =>
        await LireAsync<UtilisateurDto>(await EnvoyerAsync(HttpMethod.Get, "api/auth/moi"));

    public async Task<UtilisateurDto> ModifierMonProfilAsync(ModifierProfilDto dto) =>
        await LireAsync<UtilisateurDto>(await EnvoyerAsync(HttpMethod.Put, "api/utilisateurs/moi", dto));

    public async Task<IReadOnlyList<UtilisateurDto>> ObtenirUtilisateursAsync() =>
        await LireAsync<IReadOnlyList<UtilisateurDto>>(await EnvoyerAsync(HttpMethod.Get, "api/utilisateurs"));

    public async Task<UtilisateurDto> ChangerRoleAsync(string id, string role) =>
        await LireAsync<UtilisateurDto>(await EnvoyerAsync(HttpMethod.Put, $"api/utilisateurs/{id}/role", new ChangerRoleDto { Role = role }));

    public async Task<UtilisateurDto> ChangerActivationAsync(string id, bool estActif) =>
        await LireAsync<UtilisateurDto>(await EnvoyerAsync(HttpMethod.Put, $"api/utilisateurs/{id}/activation", new ChangerActivationDto { EstActif = estActif }));

    private async Task<HttpResponseMessage> EnvoyerAsync(HttpMethod methode, string url, object? corps = null,
        bool peutRafraichir = true)
    {
        using var requete = new HttpRequestMessage(methode, url);
        if (corps is not null)
            requete.Content = JsonContent.Create(corps);

        var token = await tokenStore.GetAccessTokenAsync();
        if (!string.IsNullOrWhiteSpace(token))
            requete.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var reponse = await http.SendAsync(requete);

        if (reponse.StatusCode == HttpStatusCode.Unauthorized && peutRafraichir && await RafraichirSessionAsync())
        {
            reponse.Dispose();
            return await EnvoyerAsync(methode, url, corps, peutRafraichir: false);
        }

        return reponse;
    }

    private async Task<bool> RafraichirSessionAsync()
    {
        await _verrouRefresh.WaitAsync();
        try
        {
            var refresh = await tokenStore.GetRefreshTokenAsync();
            if (string.IsNullOrWhiteSpace(refresh)) return false;

            var reponse = await http.PostAsJsonAsync("api/auth/refresh",
                new RafraichirTokenDto { RefreshToken = refresh });
            if (!reponse.IsSuccessStatusCode)
            {
                await tokenStore.EffacerAsync();
                authProvider.Deconnecter();
                return false;
            }

            var auth = await reponse.Content.ReadFromJsonAsync<AuthResponseDto>();
            if (auth is null) return false;

            await tokenStore.SauvegarderAsync(auth);
            await authProvider.RafraichirAsync();
            return true;
        }
        finally
        {
            _verrouRefresh.Release();
        }
    }

    private static async Task<T> LireAsync<T>(HttpResponseMessage reponse)
    {
        using (reponse)
        {
            await VerifierAsync(reponse);
            return await reponse.Content.ReadFromJsonAsync<T>()
                   ?? throw new ApiClientException("Réponse vide ou invalide de l'API.", (int)reponse.StatusCode);
        }
    }

    private static async Task VerifierAsync(HttpResponseMessage reponse)
    {
        if (reponse.IsSuccessStatusCode) return;

        var message = await reponse.Content.ReadAsStringAsync();
        try
        {
            using var document = JsonDocument.Parse(message);
            if (document.RootElement.TryGetProperty("detail", out var detail))
                message = detail.GetString() ?? message;
            else if (document.RootElement.TryGetProperty("title", out var titre))
                message = titre.GetString() ?? message;
            else if (document.RootElement.TryGetProperty("message", out var erreur))
                message = erreur.GetString() ?? message;
        }
        catch (JsonException)
        {
            // On conserve le texte brut.
        }

        throw new ApiClientException(
            string.IsNullOrWhiteSpace(message) ? "Une erreur est survenue." : message,
            (int)reponse.StatusCode);
    }
}
