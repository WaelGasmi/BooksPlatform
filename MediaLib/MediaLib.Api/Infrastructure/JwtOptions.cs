namespace MediaLib.Api.Infrastructure;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = "MediaLib.Api";
    public string Audience { get; set; } = "MediaLib.Web";
    public string Key { get; set; } = string.Empty;
    public int DureeAccessTokenMinutes { get; set; } = 15;
    public int DureeRefreshTokenJours { get; set; } = 7;
}
