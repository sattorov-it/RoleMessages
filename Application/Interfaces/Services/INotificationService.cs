using Application.Common;
using Application.DTOs.Notifications;

namespace Application.Interfaces.Services;

public interface INotificationService
{
    Task<ApiResponse<PagedResult<NotificationDto>>> GetNotificationsAsync(string userId, PageQuery query, CancellationToken ct);
    Task<ApiResponse<object>> MarkNotificationAsReadAsync(string userId, Guid id, CancellationToken ct);
    Task<ApiResponse<object>> MarkAllAsReadAsync(string userId, CancellationToken ct);
}
