using Application.DTOs.Messages;
using Application.Interfaces.Services;
using Domain.Entities;
using Microsoft.AspNetCore.SignalR;

namespace WebApi.Hubs;

// Всегда отправляем конкретным пользователям, никогда Clients.All
public class SignalRNotifier(IHubContext<MessageHub> hub) : IRealtimeNotifier
{
    public Task ReceiveMessageAsync(List<string> userIds, MessageResponseDto message)
    {
        return hub.Clients.Users(userIds).SendAsync("ReceiveMessage", message);
    }

    public Task ReceiveNotificationsAsync(List<Notification> notifications)
    {
        var tasks = notifications.Select(n => hub.Clients.User(n.UserId).SendAsync("ReceiveNotification",
            new { n.Id, n.MessageId, n.Title, n.Content, n.CreatedAt }));
        return Task.WhenAll(tasks);
    }

    public Task MessageReadAsync(string senderId, Guid messageId, string readerId)
    {
        return hub.Clients.User(senderId).SendAsync("MessageRead", new { messageId, readerId });
    }
}
