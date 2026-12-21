using Application.DTOs;
using Domain.Entities;

namespace Application.Mappers;

public static class NotificationMapper
{
    public static NotificationDto ToDto(Notification notification) => new()
    {
        Id = notification.Id,
        MessageId = notification.MessageId,
        Title = notification.Title,
        Content = notification.Content,
        IsRead = notification.IsRead,
        CreatedAt = notification.CreatedAt
    };
}
