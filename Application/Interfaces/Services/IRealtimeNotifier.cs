using Application.DTOs.Messages;
using Domain.Entities;

namespace Application.Interfaces.Services;

public interface IRealtimeNotifier
{
    Task ReceiveMessageAsync(List<string> userIds, MessageResponseDto message);
    Task ReceiveNotificationsAsync(List<Notification> notifications);
    Task MessageReadAsync(string senderId, Guid messageId, string readerId);
}
