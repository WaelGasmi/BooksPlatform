using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;

[ApiController]
[Route("api/books/cover")]
public class CoversController : ControllerBase
{
    private readonly IWebHostEnvironment _env;
    private static readonly string[] Allowed = { ".jpg", ".jpeg", ".png", ".webp", ".gif" };

    public CoversController(IWebHostEnvironment env) { _env = env; }

    private string Folder
    {
        get
        {
            var root = _env.WebRootPath ?? Path.Combine(_env.ContentRootPath, "wwwroot");
            return Path.Combine(root, "covers");
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Upload(IFormFile file)
    {
        if (file is null || file.Length == 0) return BadRequest("No file uploaded.");
        if (file.Length > 5 * 1024 * 1024) return BadRequest("Maximum cover size is 5 MB.");

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!Allowed.Contains(extension)) return BadRequest("Allowed formats: jpg, png, webp, gif.");

        Directory.CreateDirectory(Folder);
        var name = $"{Guid.NewGuid():N}{extension}";
        var path = Path.Combine(Folder, name);
        using (var stream = new FileStream(path, FileMode.Create))
            await file.CopyToAsync(stream);

        return Ok(new { url = $"/api/books/cover/{name}" });
    }

    [AllowAnonymous]
    [HttpGet("{fileName}")]
    public IActionResult Get(string fileName)
    {
        var safe = Path.GetFileName(fileName);
        if (safe != fileName) return BadRequest("Invalid file name.");

        var path = Path.Combine(Folder, safe);
        if (!System.IO.File.Exists(path)) return NotFound();

        var provider = new FileExtensionContentTypeProvider();
        if (!provider.TryGetContentType(safe, out var contentType)) contentType = "application/octet-stream";
        return PhysicalFile(path, contentType, enableRangeProcessing: true);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{fileName}")]
    public IActionResult Delete(string fileName)
    {
        var safe = Path.GetFileName(fileName);
        if (safe != fileName) return BadRequest("Invalid file name.");

        var path = Path.Combine(Folder, safe);
        if (!System.IO.File.Exists(path)) return NotFound();

        System.IO.File.Delete(path);
        return NoContent();
    }
}
