using Application.Common;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class NotificationRepository(ApplicationDbContext db) : INotificationRepository
{
    public Task AddRangeAsync(List<Notification> notifications, CancellationToken ct) => db.Notifications.AddRangeAsync(notifications, ct);
    
    public async Task<(List<Notification> Items, int Total)> GetByUserAsync(string userId, PageQuery query, CancellationToken ct)
    {
        var source = db.Notifications.AsNoTracking().Where(n => n.UserId == userId);
        var total = await source.CountAsync(ct);
        var items = await source.OrderByDescending(n => n.CreatedAt).Skip(query.Skip).Take(query.PageSize).ToListAsync(ct);
        return (items, total);
    }
    
    public Task<Notification?> GetByIdAsync(Guid id, CancellationToken ct) => db.Notifications.FirstOrDefaultAsync(n => n.Id == id, ct);
    
    public Task MarkAllAsReadAsync(string userId, CancellationToken ct)
    {
        return db.Notifications
            .Where(n => n.UserId == userId && !n.IsRead)
            .ExecuteUpdateAsync(s => s.SetProperty(n => n.IsRead, true), ct);
    }
    
    public Task SaveChangesAsync(CancellationToken ct) => db.SaveChangesAsync(ct);
}
