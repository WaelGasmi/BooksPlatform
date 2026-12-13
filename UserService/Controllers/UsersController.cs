using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUser _users;
    public UsersController(IUser users) { _users = users; }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<ActionResult> GetAll() => Ok(await _users.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult> GetById(int id)
    {
        var u = await _users.GetByIdAsync(id);
        return u is null ? NotFound() : Ok(u);
    }

    [AllowAnonymous]
    [HttpPost]
    public async Task<ActionResult> Create(User user) => Ok(await _users.CreateAsync(user));

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<ActionResult> Update(int id, User user)
    {
        var u = await _users.UpdateAsync(id, user);
        return u is null ? NotFound() : Ok(u);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id)
    {
        var ok = await _users.DeleteAsync(id);
        return ok ? NoContent() : NotFound();
    }
}
