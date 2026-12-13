using System.Text.Json;
using Microsoft.EntityFrameworkCore;

public static class DbSeeder
{
    public static void Seed(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var ctx = scope.ServiceProvider.GetRequiredService<BookDbContext>();
        ctx.Database.Migrate();
        if (ctx.Books.Any()) return;

        var path = Path.Combine(AppContext.BaseDirectory, "Data", "seed.json");
        if (!File.Exists(path)) path = Path.Combine(Directory.GetCurrentDirectory(), "Data", "seed.json");
        if (!File.Exists(path)) return;

        var doc = JsonDocument.Parse(File.ReadAllText(path));
        foreach (var b in doc.RootElement.GetProperty("books").EnumerateArray())
        {
            ctx.Books.Add(new Book
            {
                Id = b.GetProperty("id").GetInt32(),
                Title = b.GetProperty("title").GetString()!,
                Authors = b.GetProperty("authors").EnumerateArray().Select(x => x.GetString()!).ToList(),
                Genres = b.GetProperty("genres").EnumerateArray().Select(x => x.GetString()!).ToList(),
                ISBN = b.GetProperty("isbn").GetString()!,
                PosterUrl = b.TryGetProperty("posterUrl", out var pu) ? pu.GetString() : null,
                Price = b.GetProperty("price").GetDecimal(),
                Description = b.GetProperty("description").GetString()!,
                NbPages = b.GetProperty("nbPages").GetInt32(),
                PublicationYear = b.TryGetProperty("publicationYear", out var py) ? py.GetInt32() : null,
                Language = b.TryGetProperty("language", out var lang) ? lang.GetString() : null,
                Publisher = b.TryGetProperty("publisher", out var pub) ? pub.GetString() : null,
                AuthorUserId = b.GetProperty("authorUserId").GetInt32(),
                CreatedAt = DateTime.UtcNow
            });
        }
        ctx.SaveChanges();
    }
}
