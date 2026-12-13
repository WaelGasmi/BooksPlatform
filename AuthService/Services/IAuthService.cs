using AuthService.Models;

namespace AuthService.Services;

public interface IAuthService
{
    Task<AuthModel> RegisterAsync(RegisterModel model);
    Task<AuthModel> GetTokenAsync(LoginModel model);
    Task<string> PromoteAsync(PromoteModel model, string authHeader);
}
