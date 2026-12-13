using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using MediaLib.Shared.Dto;
using Microsoft.AspNetCore.Components.Authorization;

namespace MediaLib.Web.Client.Services;

/// <summary>AuthenticationStateProvider qui lit le JWT stocké et extrait ses claims.</summary>
public sealed class JwtAuthenticationStateProvider(
    TokenStore tokenStore,
    HttpClient http) : AuthenticationStateProvider
{
    private readonly SemaphoreSlim _verrou = new(1, 1);
    private AuthenticationState? _etat;

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        if (_etat is not null) return _etat;

        await _verrou.WaitAsync();
        try
        {
            if (_etat is not null) return _etat;

            var token = await tokenStore.GetAccessTokenAsync();
            if (string.IsNullOrWhiteSpace(token))
                return _etat = Anonyme();

            var claims = ExtraireClaims(token);
            if (claims.Count == 0)
                return _etat = Anonyme();

            if (EstExpire(claims))
            {
                var nouveauToken = await RafraichirTokenAsync();
                if (nouveauToken is null)
                    return _etat = Anonyme();

                claims = ExtraireClaims(nouveauToken);
                if (claims.Count == 0)
                    return _etat = Anonyme();
            }

            return _etat = new AuthenticationState(
                new ClaimsPrincipal(new ClaimsIdentity(claims, "jwt", ClaimTypes.Name, ClaimTypes.Role)));
        }
        finally
        {
            _verrou.Release();
        }
    }

    public async Task RafraichirAsync()
    {
        _etat = null;
        var etat = await GetAuthenticationStateAsync();
        NotifyAuthenticationStateChanged(Task.FromResult(etat));
    }

    public void Deconnecter()
    {
        _etat = Anonyme();
        NotifyAuthenticationStateChanged(Task.FromResult(_etat));
    }

    private async Task<string?> RafraichirTokenAsync()
    {
        var refresh = await tokenStore.GetRefreshTokenAsync();
        if (string.IsNullOrWhiteSpace(refresh)) return null;

        try
        {
            using var reponse = await http.PostAsJsonAsync("api/auth/refresh",
                new RafraichirTokenDto { RefreshToken = refresh });

            if (!reponse.IsSuccessStatusCode)
            {
                if (reponse.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
                    await tokenStore.EffacerAsync();
                return null;
            }

            var auth = await reponse.Content.ReadFromJsonAsync<AuthResponseDto>();
            if (auth is null) return null;

            await tokenStore.SauvegarderAsync(auth);
            return auth.AccessToken;
        }
        catch (HttpRequestException)
        {
            // L'API est indisponible : on conserve les jetons pour réessayer plus tard.
            return null;
        }
    }

    private static AuthenticationState Anonyme() =>
        new(new ClaimsPrincipal(new ClaimsIdentity()));

    private static bool EstExpire(IEnumerable<Claim> claims)
    {
        var expiration = claims.FirstOrDefault(c => c.Type == "exp")?.Value;
        return long.TryParse(expiration, out var secondes) &&
               DateTimeOffset.FromUnixTimeSeconds(secondes) <= DateTimeOffset.UtcNow;
    }

    private static List<Claim> ExtraireClaims(string token)
    {
        var claims = new List<Claim>();
        var parties = token.Split('.');
        if (parties.Length < 2) return claims;

        try
        {
            var base64 = parties[1].Replace('-', '+').Replace('_', '/');
            base64 = base64.PadRight(base64.Length + (4 - base64.Length % 4) % 4, '=');
            var json = Encoding.UTF8.GetString(Convert.FromBase64String(base64));
            using var document = JsonDocument.Parse(json);

            foreach (var propriete in document.RootElement.EnumerateObject())
            {
                var type = NormaliserType(propriete.Name);
                var valeurs = propriete.Value.ValueKind == JsonValueKind.Array
                    ? propriete.Value.EnumerateArray().Select(v => v.ToString()).ToList()
                    : [propriete.Value.ToString()];

                foreach (var valeur in valeurs)
                    claims.Add(new Claim(type, valeur));
            }
        }
        catch (FormatException)
        {
            return [];
        }
        catch (JsonException)
        {
            return [];
        }

        return claims;
    }

    private static string NormaliserType(string nom) => nom switch
    {
        "sub" or ClaimTypes.NameIdentifier => ClaimTypes.NameIdentifier,
        "name" or "unique_name" or ClaimTypes.Name => ClaimTypes.Name,
        "email" or ClaimTypes.Email => ClaimTypes.Email,
        "role" or "roles" or ClaimTypes.Role => ClaimTypes.Role,
        "given_name" or ClaimTypes.GivenName => ClaimTypes.GivenName,
        "family_name" or ClaimTypes.Surname => ClaimTypes.Surname,
        _ => nom
    };
}
