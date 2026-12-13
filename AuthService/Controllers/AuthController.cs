using AuthService.Models;
using AuthService.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthService.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IAuthService _auth;
    public AuthController(IAuthService auth) { _auth = auth; }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterModel model)
    {
        var r = await _auth.RegisterAsync(model);
        return r.IsAuthenticated ? Ok(r) : BadRequest(r.Message);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginModel model)
    {
        var r = await _auth.GetTokenAsync(model);
        return r.IsAuthenticated ? Ok(r) : BadRequest(r.Message);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("promote")]
    public async Task<IActionResult> Promote(PromoteModel model)
    {
        var r = await _auth.PromoteAsync(model, Request.Headers.Authorization.ToString());
        return string.IsNullOrEmpty(r) ? Ok() : BadRequest(r);
    }
}
