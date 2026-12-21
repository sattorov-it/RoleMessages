using Application.Common;
using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface INotificationRepository
{
    Task AddRangeAsync(List<Notification> notifications, CancellationToken ct);
    Task<(List<Notification> Items, int Total)> GetByUserAsync(string userId, PageQuery query, CancellationToken ct);
    Task<Notification?> GetByIdAsync(Guid id, CancellationToken ct);
    Task MarkAllAsReadAsync(string userId, CancellationToken ct);
    Task SaveChangesAsync(CancellationToken ct);
}
