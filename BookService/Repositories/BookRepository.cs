using Microsoft.EntityFrameworkCore;

public class BookRepository : IBook
{
    private readonly BookDbContext _ctx;
    public BookRepository(BookDbContext ctx) { _ctx = ctx; }
    public async Task<IEnumerable<Book>> GetAllAsync() => await _ctx.Books.ToListAsync();
    public async Task<Book?> GetByIdAsync(int id) => await _ctx.Books.FindAsync(id);
    public async Task<Book> CreateAsync(Book book) { _ctx.Books.Add(book); await _ctx.SaveChangesAsync(); return book; }
    public async Task<Book?> UpdateAsync(int id, Book book, int userId, bool isAdmin)
    {
        var existing = await _ctx.Books.FindAsync(id);
        if (existing is null) return null;
        if (!isAdmin && existing.AuthorUserId != userId) return null;
        existing.Title = book.Title; existing.Authors = book.Authors; existing.Genres = book.Genres; existing.ISBN = book.ISBN; existing.PosterUrl = book.PosterUrl; existing.Price = book.Price; existing.NbPages = book.NbPages;
        existing.PublicationYear = book.PublicationYear; existing.Language = book.Language; existing.Publisher = book.Publisher; existing.Description = book.Description;
        await _ctx.SaveChangesAsync();
        return existing;
    }
    public async Task<bool> DeleteAsync(int id, int userId, bool isAdmin)
    {
        var existing = await _ctx.Books.FindAsync(id);
        if (existing is null) return false;
        if (!isAdmin && existing.AuthorUserId != userId) return false;
        _ctx.Books.Remove(existing); await _ctx.SaveChangesAsync(); return true;
    }
}
