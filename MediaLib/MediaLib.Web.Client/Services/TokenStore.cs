using MediaLib.Shared.Dto;
using Microsoft.JSInterop;

namespace MediaLib.Web.Client.Services;

/// <summary>Stockage navigateur des jetons (localStorage) et notification des changements.</summary>
public sealed class TokenStore(IJSRuntime js)
{
    private const string CleAccess = "medialib.access_token";
    private const string CleRefresh = "medialib.refresh_token";
    private const string CleExpiration = "medialib.expire_le";

    public event Action? SessionModifiee;

    public Task<string?> GetAccessTokenAsync() =>
        js.InvokeAsync<string?>("localStorage.getItem", CleAccess).AsTask();

    public Task<string?> GetRefreshTokenAsync() =>
        js.InvokeAsync<string?>("localStorage.getItem", CleRefresh).AsTask();

    public async Task<DateTime?> GetExpirationAsync()
    {
        var valeur = await js.InvokeAsync<string?>("localStorage.getItem", CleExpiration);
        return DateTime.TryParse(valeur, null, System.Globalization.DateTimeStyles.RoundtripKind, out var date)
            ? date
            : null;
    }

    public async Task SauvegarderAsync(AuthResponseDto auth)
    {
        await js.InvokeVoidAsync("localStorage.setItem", CleAccess, auth.AccessToken);
        await js.InvokeVoidAsync("localStorage.setItem", CleRefresh, auth.RefreshToken);
        await js.InvokeVoidAsync("localStorage.setItem", CleExpiration, auth.ExpireLe.ToString("O"));
        SessionModifiee?.Invoke();
    }

    public async Task EffacerAsync()
    {
        await js.InvokeVoidAsync("localStorage.removeItem", CleAccess);
        await js.InvokeVoidAsync("localStorage.removeItem", CleRefresh);
        await js.InvokeVoidAsync("localStorage.removeItem", CleExpiration);
        SessionModifiee?.Invoke();
    }
}
