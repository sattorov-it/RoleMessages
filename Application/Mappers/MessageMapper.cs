using Application.DTOs;
using Domain.Entities;
using Domain.Enums;

namespace Application.Mappers;

public static class MessageMapper
{
    public static MessageResponseDto ToDto(Message message, string userId) => new()
    {
        Id = message.Id,
        Subject = message.Subject,
        Content = message.Content,
        SenderId = message.SenderId,
        SenderName = message.Sender?.FullName ?? "",
        MessageType = message.MessageType,
        Status = message.Recipients.Any(r => r.IsRead) ? MessageStatus.Read : MessageStatus.Sent,
        CreatedAt = message.CreatedAt,
        IsRead = IsRead(message, userId),
        // У объявления нет адресатов: записи в Recipients там только отметки о прочтении
        RecipientIds = message.MessageType == MessageType.Announcement
            ? new List<string>()
            : message.Recipients.Select(r => r.RecipientId).ToList(),
        Attachments = message.Attachments.Select(AttachmentMapper.ToDto).ToList()
    };

    public static MessageListDto ToListDto(Message message, string userId) => new()
    {
        Id = message.Id,
        Subject = message.Subject,
        SenderName = message.Sender?.FullName ?? "",
        MessageType = message.MessageType,
        CreatedAt = message.CreatedAt,
        IsRead = IsRead(message, userId)
    };

    public static FeedItemDto ToFeedItem(Message message) => new()
    {
        Id = message.Id,
        Title = message.Subject,
        Content = message.Content,
        SenderName = message.Sender?.FullName,
        MessageType = message.MessageType,
        CreatedAt = message.CreatedAt
    };

    private static bool IsRead(Message message, string userId)
    {
        return message.SenderId == userId || message.Recipients.Any(r => r.RecipientId == userId && r.IsRead);
    }
}
