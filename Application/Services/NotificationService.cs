using Application.Common;
using Application.DTOs.Notifications;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;

namespace Application.Services;

public class NotificationService(INotificationRepository notifications) : INotificationService
{
    public async Task<ApiResponse<PagedResult<NotificationDto>>> GetNotificationsAsync(string userId, PageQuery query, CancellationToken ct)
    {
        var (items, total) = await notifications.GetByUserAsync(userId, query, ct);
        var result = items.Select(n => new NotificationDto
        {
            Id = n.Id,
            MessageId = n.MessageId,
            Title = n.Title,
            Content = n.Content,
            IsRead = n.IsRead,
            CreatedAt = n.CreatedAt
        }).ToList();
        return ApiResponse<PagedResult<NotificationDto>>.Ok(query.ToResult(result, total));
    }

    public async Task<ApiResponse<object>> MarkNotificationAsReadAsync(string userId, Guid id, CancellationToken ct)
    {
        var notification = await notifications.GetByIdAsync(id, ct);
        if (notification == null || notification.UserId != userId)
            return ApiResponse<object>.Fail(404, "Notification not found");

        notification.IsRead = true;
        await notifications.SaveChangesAsync(ct);
        return ApiResponse<object>.Ok(null, "Marked as read");
    }

    public async Task<ApiResponse<object>> MarkAllAsReadAsync(string userId, CancellationToken ct)
    {
        await notifications.MarkAllAsReadAsync(userId, ct);
        return ApiResponse<object>.Ok(null, "All notifications marked as read");
    }
}
