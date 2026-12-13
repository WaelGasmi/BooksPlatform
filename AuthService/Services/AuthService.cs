using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text;
using AuthService.Helpers;
using AuthService.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace AuthService.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _users;
    private readonly RoleManager<IdentityRole> _roles;
    private readonly JWT _jwt;
    private readonly IConfiguration _config;
    private readonly IHttpClientFactory _http;

    public AuthService(UserManager<ApplicationUser> users, RoleManager<IdentityRole> roles, IOptions<JWT> jwt, IConfiguration config, IHttpClientFactory http)
    {
        _users = users; _roles = roles; _jwt = jwt.Value; _config = config; _http = http;
    }

    private string AdminEmail => _config["Admin:Email"] ?? string.Empty;

    public async Task<AuthModel> RegisterAsync(RegisterModel model)
    {
        if (await _users.FindByEmailAsync(model.Email) is not null)
            return new AuthModel { Message = "Email is already registered!" };

        var roleName = model.Email.Equals(AdminEmail, StringComparison.OrdinalIgnoreCase) ? "Admin" : "Reader";

        var client = _http.CreateClient("UserService");
        var resp = await client.PostAsJsonAsync("api/users", new { FirstName = model.FirstName, LastName = model.LastName, Email = model.Email, Role = roleName });
        if (!resp.IsSuccessStatusCode) return new AuthModel { Message = "Could not create user profile." };
        var created = await resp.Content.ReadFromJsonAsync<UserResponse>();
        if (created is null) return new AuthModel { Message = "Could not read user profile." };

        if (!await _roles.RoleExistsAsync(roleName)) await _roles.CreateAsync(new IdentityRole(roleName));

        var user = new ApplicationUser { UserName = model.Email, Email = model.Email, FirstName = model.FirstName, LastName = model.LastName };
        var result = await _users.CreateAsync(user, model.Password);
        if (!result.Succeeded) return new AuthModel { Message = string.Join(",", result.Errors.Select(e => e.Description)) };

        await _users.AddToRoleAsync(user, roleName);
        await _users.AddClaimAsync(user, new Claim("userId", created.Id.ToString()));

        var token = await CreateJwt(user);
        return new AuthModel { Email = user.Email, IsAuthenticated = true, Roles = new List<string> { roleName }, Token = new JwtSecurityTokenHandler().WriteToken(token), ExpiresOn = token.ValidTo };
    }

    public async Task<AuthModel> GetTokenAsync(LoginModel model)
    {
        var user = await _users.FindByEmailAsync(model.Email);
        if (user is null || !await _users.CheckPasswordAsync(user, model.Password))
            return new AuthModel { Message = "Email or Password is incorrect!" };

        var token = await CreateJwt(user);
        var roles = await _users.GetRolesAsync(user);
        return new AuthModel { Email = user.Email, IsAuthenticated = true, Roles = roles.ToList(), Token = new JwtSecurityTokenHandler().WriteToken(token), ExpiresOn = token.ValidTo };
    }

    public async Task<string> PromoteAsync(PromoteModel model, string authHeader)
    {
        var role = model.Role;
        if (role != "Author" && role != "Admin" && role != "Reader") return "Invalid role";

        var user = await _users.FindByEmailAsync(model.Email);
        if (user is null) return "User not found";

        // keep the UserService profile in sync with the Identity role
        var client = _http.CreateClient("UserService");
        if (!string.IsNullOrWhiteSpace(authHeader))
            client.DefaultRequestHeaders.Authorization = System.Net.Http.Headers.AuthenticationHeaderValue.Parse(authHeader);

        var profiles = await client.GetFromJsonAsync<List<UserResponse>>("api/users");
        var profile = profiles?.FirstOrDefault(p => p.Email.Equals(model.Email, StringComparison.OrdinalIgnoreCase));
        if (profile is null) return "User profile not found";

        if (profile.Role != role)
        {
            profile.Role = role;
            var response = await client.PutAsJsonAsync($"api/users/{profile.Id}", profile);
            if (!response.IsSuccessStatusCode) return "Could not update user profile.";
        }

        if (await _users.IsInRoleAsync(user, role)) return string.Empty;
        if (!await _roles.RoleExistsAsync(role)) await _roles.CreateAsync(new IdentityRole(role));
        var result = await _users.AddToRoleAsync(user, role);
        return result.Succeeded ? string.Empty : "Something went wrong";
    }

    private async Task<JwtSecurityToken> CreateJwt(ApplicationUser user)
    {
        var claims = await _users.GetClaimsAsync(user);
        var roles = await _users.GetRolesAsync(user);
        var all = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Email ?? ""),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email ?? ""),
            new("uid", user.Id)
        };
        all.AddRange(claims);
        all.AddRange(roles.Select(r => new Claim("roles", r)));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key));
        return new JwtSecurityToken(_jwt.Issuer, _jwt.Audience, all, expires: DateTime.Now.AddDays(_jwt.DurationInDays), signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));
    }
}
