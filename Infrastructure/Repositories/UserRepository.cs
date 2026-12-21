using Application.Common;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class UserRepository(ApplicationDbContext context) : IUserRepository
{
    private readonly ApplicationDbContext _context = context;

    public async Task<(List<AppUser> Items, int Total)> GetPageAsync(PageQuery query, bool onlyActive, CancellationToken ct)
    {
        var source = _context.Users.AsNoTracking();
        if (onlyActive)
            source = source.Where(u => !u.IsBlocked);

        var total = await source.CountAsync(ct);
        var items = await source.OrderBy(u => u.LastName).ThenBy(u => u.Id).Skip(query.Skip).Take(query.PageSize).ToListAsync(ct);
        return (items, total);
    }

    public async Task<AppUser?> GetByIdAsync(string id, CancellationToken ct)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.Id == id, ct);
    }

    public async Task<List<string>> GetActiveIdsAsync(List<string> ids, CancellationToken ct)
    {
        return await _context.Users.Where(u => ids.Contains(u.Id) && !u.IsBlocked).Select(u => u.Id).ToListAsync(ct);
    }

    public async Task<List<string>> GetAllActiveIdsAsync(CancellationToken ct)
    {
        return await _context.Users.Where(u => !u.IsBlocked).Select(u => u.Id).ToListAsync(ct);
    }

    public async Task ResetTokensAsync(AppUser user, CancellationToken ct)
    {
        user.SecurityStamp = Guid.NewGuid().ToString();
        await _context.SaveChangesAsync(ct);
    }

    public async Task SaveChangesAsync(CancellationToken ct)
    {
        await _context.SaveChangesAsync(ct);
    }
}
