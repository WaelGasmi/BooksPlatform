using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BooksController : ControllerBase
{
    private readonly IBook _books;
    public BooksController(IBook books) { _books = books; }

    private int CurrentUserId() { var v = User.FindFirstValue("userId") ?? User.FindFirstValue("sub"); return int.TryParse(v, out var id) ? id : 0; }
    private bool IsAdmin() => User.IsInRole("Admin");

    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult> GetAll() => Ok(await _books.GetAllAsync());

    [AllowAnonymous]
    [HttpGet("{id:int}")]
    public async Task<ActionResult> GetById(int id)
    {
        var b = await _books.GetByIdAsync(id);
        return b is null ? NotFound() : Ok(b);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult> Create(Book book)
    {
        book.AuthorUserId = CurrentUserId();
        return Ok(await _books.CreateAsync(book));
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<ActionResult> Update(int id, Book book)
    {
        var b = await _books.UpdateAsync(id, book, CurrentUserId(), IsAdmin());
        return b is null ? Forbid() : Ok(b);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id)
    {
        var ok = await _books.DeleteAsync(id, CurrentUserId(), IsAdmin());
        return ok ? NoContent() : Forbid();
    }
}
