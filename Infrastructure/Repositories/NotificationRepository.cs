using Application.Common;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class NotificationRepository(ApplicationDbContext context) : INotificationRepository
{
    private readonly ApplicationDbContext _context = context;

    public async Task AddRangeAsync(List<Notification> notifications, CancellationToken ct)
    {
        await _context.Notifications.AddRangeAsync(notifications, ct);
    }

    public async Task<(List<Notification> Items, int Total)> GetByUserAsync(string userId, PageQuery query, CancellationToken ct)
    {
        var source = _context.Notifications.AsNoTracking().Where(n => n.UserId == userId);
        var total = await source.CountAsync(ct);
        var items = await source.OrderByDescending(n => n.CreatedAt).Skip(query.Skip).Take(query.PageSize).ToListAsync(ct);
        return (items, total);
    }

    public async Task<Notification?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        return await _context.Notifications.FirstOrDefaultAsync(n => n.Id == id, ct);
    }

    public async Task MarkAllAsReadAsync(string userId, CancellationToken ct)
    {
        await _context.Notifications
            .Where(n => n.UserId == userId && !n.IsRead)
            .ExecuteUpdateAsync(s => s.SetProperty(n => n.IsRead, true), ct);
    }

    public async Task SaveChangesAsync(CancellationToken ct)
    {
        await _context.SaveChangesAsync(ct);
    }
}
