using System.Net;
using Application.Common;
using Application.DTOs;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Mappers;

namespace Application.Services;

public class NotificationService(INotificationRepository notifications) : INotificationService
{
    private readonly INotificationRepository _notifications = notifications;

    public async Task<ApiResponse<PagedResult<NotificationDto>>> GetNotificationsAsync(string userId, PageQuery query, CancellationToken ct)
    {
        var (items, total) = await _notifications.GetByUserAsync(userId, query, ct);
        var result = items.Select(NotificationMapper.ToDto).ToList();
        return new ApiResponse<PagedResult<NotificationDto>>(HttpStatusCode.OK, "Success", query.ToResult(result, total));
    }

    public async Task<ApiResponse<object>> MarkNotificationAsReadAsync(string userId, Guid id, CancellationToken ct)
    {
        var notification = await _notifications.GetByIdAsync(id, ct);
        if (notification == null || notification.UserId != userId)
            return new ApiResponse<object>(HttpStatusCode.NotFound, "Notification not found");

        notification.IsRead = true;
        await _notifications.SaveChangesAsync(ct);
        return new ApiResponse<object>(HttpStatusCode.OK, "Marked as read");
    }

    public async Task<ApiResponse<object>> MarkAllAsReadAsync(string userId, CancellationToken ct)
    {
        await _notifications.MarkAllAsReadAsync(userId, ct);
        return new ApiResponse<object>(HttpStatusCode.OK, "All notifications marked as read");
    }
}
