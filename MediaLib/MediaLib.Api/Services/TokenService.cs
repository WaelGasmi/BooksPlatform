using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using MediaLib.Api.Data;
using MediaLib.Api.Infrastructure;
using MediaLib.Api.Models;
using MediaLib.Shared.Dto;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace MediaLib.Api.Services;

/// <summary>Création et validation des jetons JWT et des refresh tokens.</summary>
public sealed class TokenService(
    UserManager<Utilisateur> userManager,
    MediaLibDbContext db,
    IOptions<JwtOptions> options)
{
    private readonly JwtOptions _options = options.Value;

    public async Task<AuthResponseDto> CreerReponseAsync(Utilisateur utilisateur, CancellationToken ct = default)
    {
        var roles = await userManager.GetRolesAsync(utilisateur);
        var (accessToken, expireLe) = CreerAccessToken(utilisateur, roles);
        var refreshToken = await CreerRefreshTokenAsync(utilisateur, ct);

        return new AuthResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            ExpireLe = expireLe,
            Utilisateur = utilisateur.ToDto(roles)
        };
    }

    public async Task<(Utilisateur Utilisateur, RefreshToken Jeton)> ValiderRefreshTokenAsync(string tokenBrut, CancellationToken ct = default)
    {
        var hash = Hasher(tokenBrut);
        var jeton = await db.RefreshTokens
            .Include(t => t.Utilisateur)
            .FirstOrDefaultAsync(t => t.TokenHash == hash, ct);

        if (jeton is null || jeton.EstRevoque || jeton.ExpireLe <= DateTime.UtcNow)
            throw new NonAutoriseException("Refresh token invalide ou expiré.");

        return (jeton.Utilisateur, jeton);
    }

    public async Task RevoquerAsync(string tokenBrut, CancellationToken ct = default)
    {
        var hash = Hasher(tokenBrut);
        var jeton = await db.RefreshTokens.FirstOrDefaultAsync(t => t.TokenHash == hash, ct);
        if (jeton is null || jeton.EstRevoque) return;

        jeton.RevoqueLe = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
    }

    private (string Token, DateTime ExpireLe) CreerAccessToken(Utilisateur utilisateur, IEnumerable<string> roles)
    {
        var expireLe = DateTime.UtcNow.AddMinutes(_options.DureeAccessTokenMinutes);
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, utilisateur.Id),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString("N")),
            new(ClaimTypes.NameIdentifier, utilisateur.Id),
            new(ClaimTypes.Name, utilisateur.Email ?? string.Empty),
            new(ClaimTypes.Email, utilisateur.Email ?? string.Empty),
            new(ClaimTypes.GivenName, utilisateur.Prenom),
            new(ClaimTypes.Surname, utilisateur.Nom)
        };
        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

        var cle = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.Key));
        var handler = new JsonWebTokenHandler();
        var token = handler.CreateToken(new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = expireLe,
            Issuer = _options.Issuer,
            Audience = _options.Audience,
            SigningCredentials = new SigningCredentials(cle, SecurityAlgorithms.HmacSha256)
        });

        return (token, expireLe);
    }

    private async Task<string> CreerRefreshTokenAsync(Utilisateur utilisateur, CancellationToken ct)
    {
        var brut = WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(64));
        db.RefreshTokens.Add(new RefreshToken
        {
            TokenHash = Hasher(brut),
            UtilisateurId = utilisateur.Id,
            CreeLe = DateTime.UtcNow,
            ExpireLe = DateTime.UtcNow.AddDays(_options.DureeRefreshTokenJours)
        });
        await db.SaveChangesAsync(ct);
        return brut;
    }

    private static string Hasher(string token) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}
