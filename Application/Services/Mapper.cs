using Application.DTOs.Attachments;
using Application.DTOs.Messages;
using Application.DTOs.Replies;
using Application.DTOs.Users;
using Domain.Entities;
using Domain.Enums;

namespace Application.Services;

public static class Mapper
{
    public static UserDto ToDto(AppUser user) => new()
    {
        Id = user.Id,
        FirstName = user.FirstName,
        LastName = user.LastName,
        Email = user.Email ?? "",
        UserName = user.UserName ?? "",
        Role = user.Role,
        IsBlocked = user.IsBlocked,
        CreatedAt = user.CreatedAt
    };

    public static AttachmentDto ToDto(Attachment a) => new()
    {
        Id = a.Id,
        FileName = a.FileName,
        ContentType = a.ContentType,
        FileSize = a.FileSize,
        UploadedAt = a.UploadedAt
    };

    public static ReplyDto ToDto(MessageReply reply) => new()
    {
        Id = reply.Id,
        MessageId = reply.MessageId,
        SenderId = reply.SenderId,
        SenderName = reply.Sender?.FullName ?? "",
        Content = reply.Content,
        CreatedAt = reply.CreatedAt,
        Attachments = reply.Attachments.Select(ToDto).ToList()
    };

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
        Attachments = message.Attachments.Select(ToDto).ToList()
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

    private static bool IsRead(Message message, string userId)
    {
        return message.SenderId == userId || message.Recipients.Any(r => r.RecipientId == userId && r.IsRead);
    }
}
