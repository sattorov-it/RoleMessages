using Application.Common;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class UserRepository(ApplicationDbContext db) : IUserRepository
{
    public async Task<(List<AppUser> Items, int Total)> GetPageAsync(PageQuery query, bool onlyActive, CancellationToken ct)
    {
        var source = db.Users.AsNoTracking();
        if (onlyActive)
            source = source.Where(u => !u.IsBlocked);
    
        var total = await source.CountAsync(ct);
        var items = await source.OrderBy(u => u.LastName).ThenBy(u => u.Id).Skip(query.Skip).Take(query.PageSize).ToListAsync(ct);
        return (items, total);
    }
    
    public Task<AppUser?> GetByIdAsync(string id, CancellationToken ct) => db.Users.FirstOrDefaultAsync(u => u.Id == id, ct);
    
    public Task<List<string>> GetActiveIdsAsync(List<string> ids, CancellationToken ct)
    {
        return db.Users.Where(u => ids.Contains(u.Id) && !u.IsBlocked).Select(u => u.Id).ToListAsync(ct);
    }
    
    public Task<List<string>> GetAllActiveIdsAsync(CancellationToken ct)
    {
        return db.Users.Where(u => !u.IsBlocked).Select(u => u.Id).ToListAsync(ct);
    }
    
    public Task ResetTokensAsync(AppUser user, CancellationToken ct)
    {
        user.SecurityStamp = Guid.NewGuid().ToString();
        return db.SaveChangesAsync(ct);
    }
    
    public Task SaveChangesAsync(CancellationToken ct) => db.SaveChangesAsync(ct);
}
