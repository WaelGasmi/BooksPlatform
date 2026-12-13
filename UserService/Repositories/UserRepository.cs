using Microsoft.EntityFrameworkCore;

public class UserRepository : IUser
{
    private readonly UserDbContext _ctx;
    public UserRepository(UserDbContext ctx) { _ctx = ctx; }
    public async Task<IEnumerable<User>> GetAllAsync() => await _ctx.Users.ToListAsync();
    public async Task<User?> GetByIdAsync(int id) => await _ctx.Users.FindAsync(id);
    public async Task<User> CreateAsync(User user) { _ctx.Users.Add(user); await _ctx.SaveChangesAsync(); return user; }
    public async Task<User?> UpdateAsync(int id, User user)
    {
        var existing = await _ctx.Users.FindAsync(id);
        if (existing is null) return null;
        existing.FirstName = user.FirstName; existing.LastName = user.LastName; existing.Email = user.Email; existing.Role = user.Role;
        await _ctx.SaveChangesAsync();
        return existing;
    }
    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await _ctx.Users.FindAsync(id);
        if (existing is null) return false;
        _ctx.Users.Remove(existing); await _ctx.SaveChangesAsync(); return true;
    }
}
