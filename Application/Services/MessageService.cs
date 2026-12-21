using Application.Common;
using Application.DTOs.Messages;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Validators;
using Domain.Entities;
using Domain.Enums;

namespace Application.Services;

public class MessageService(
    IMessageRepository messages,
    IUserRepository users,
    INotificationRepository notifications,
    IAuditLogRepository audit,
    IRealtimeNotifier notifier) : IMessageService
{
    public async Task<ApiResponse<MessageResponseDto>> CreateMessageAsync(string userId, CreateMessageDto dto, CancellationToken ct)
    {
        var errors = MessageValidator.Validate(dto);
        if (errors.Count > 0)
            return ApiResponse<MessageResponseDto>.Fail(400, "Validation failed", errors);

        var recipientIds = new List<string>();
        if (dto.MessageType != MessageType.Announcement)
        {
            recipientIds = (dto.RecipientIds ?? new()).Distinct().Where(id => id != userId).ToList();
            var minimum = dto.MessageType == MessageType.Group ? 2 : 1;
            if (recipientIds.Count < minimum)
                return ApiResponse<MessageResponseDto>.Fail(400, $"At least {minimum} recipient(s) required");

            var activeIds = await users.GetActiveIdsAsync(recipientIds, ct);
            if (activeIds.Count != recipientIds.Count)
                return ApiResponse<MessageResponseDto>.Fail(400, "Some recipients do not exist or are blocked");
        }

        var message = new Message
        {
            SenderId = userId, // отправитель берётся только из токена
            Subject = dto.Subject.Trim(),
            Content = dto.Content.Trim(),
            MessageType = dto.MessageType,
            Recipients = recipientIds.Select(id => new MessageRecipient { RecipientId = id }).ToList()
        };

        var targets = dto.MessageType == MessageType.Announcement
            ? (await users.GetAllActiveIdsAsync(ct)).Where(id => id != userId).ToList()
            : recipientIds;

        var newNotifications = targets.Select(id => new Notification
        {
            UserId = id,
            MessageId = message.Id,
            Title = dto.MessageType == MessageType.Announcement ? "Новое объявление" : "Новое сообщение",
            Content = "Откройте, чтобы прочитать" // текст сообщения в уведомление не кладём
        }).ToList();

        await messages.AddAsync(message, ct);
        await notifications.AddRangeAsync(newNotifications, ct);
        // Один SaveChanges = одна транзакция: сообщение, получатели и уведомления
        await messages.SaveChangesAsync(ct);

        var saved = await messages.GetByIdAsync(message.Id, ct);
        var result = Mapper.ToDto(saved!, userId);

        var pushed = Mapper.ToDto(saved!, userId);
        pushed.IsRead = false;
        await notifier.ReceiveMessageAsync(targets, pushed);
        await notifier.ReceiveNotificationsAsync(newNotifications);

        return ApiResponse<MessageResponseDto>.Ok(result, "Message created successfully", 201);
    }

    public async Task<ApiResponse<PagedResult<FeedItemDto>>> GetFeedAsync(string userId, PageQuery query, CancellationToken ct)
    {
        var (items, total) = await messages.GetFeedAsync(query, ct);
        var feed = items.Select(message => ToFeedItem(message, userId)).ToList();
        return ApiResponse<PagedResult<FeedItemDto>>.Ok(query.ToResult(feed, total));
    }

    private static FeedItemDto ToFeedItem(Message message, string userId)
    {
        if (!AccessRules.CanRead(message, userId))
            return new FeedItemDto { IsConfidential = true, Title = "Конфиденциальное сообщение" };

        return new FeedItemDto
        {
            Id = message.Id,
            Title = message.Subject,
            Content = message.Content,
            SenderName = message.Sender?.FullName,
            MessageType = message.MessageType,
            CreatedAt = message.CreatedAt
        };
    }

    public async Task<ApiResponse<MessageResponseDto>> GetMessageByIdAsync(string userId, Guid id, CancellationToken ct)
    {
        var message = await messages.GetByIdAsync(id, ct);
        if (message == null)
            return ApiResponse<MessageResponseDto>.Fail(404, "Message not found");
        if (!AccessRules.CanRead(message, userId))
            return ApiResponse<MessageResponseDto>.Fail(403, "Access denied");

        return ApiResponse<MessageResponseDto>.Ok(Mapper.ToDto(message, userId));
    }

    public async Task<ApiResponse<PagedResult<MessageListDto>>> GetMyMessagesAsync(string userId, PageQuery query, CancellationToken ct)
    {
        return ToList(await messages.GetMyAsync(userId, query, ct), userId, query);
    }

    public async Task<ApiResponse<PagedResult<MessageListDto>>> GetInboxAsync(string userId, PageQuery query, CancellationToken ct)
    {
        return ToList(await messages.GetInboxAsync(userId, query, ct), userId, query);
    }

    public async Task<ApiResponse<PagedResult<MessageListDto>>> GetSentMessagesAsync(string userId, PageQuery query, CancellationToken ct)
    {
        return ToList(await messages.GetSentAsync(userId, query, ct), userId, query);
    }

    private static ApiResponse<PagedResult<MessageListDto>> ToList((List<Message> Items, int Total) page, string userId, PageQuery query)
    {
        var items = page.Items.Select(m => Mapper.ToListDto(m, userId)).ToList();
        return ApiResponse<PagedResult<MessageListDto>>.Ok(query.ToResult(items, page.Total));
    }

    public async Task<ApiResponse<object>> MarkAsReadAsync(string userId, Guid id, CancellationToken ct)
    {
        var message = await messages.GetByIdAsync(id, ct);
        if (message == null)
            return ApiResponse<object>.Fail(404, "Message not found");
        if (!AccessRules.CanRead(message, userId))
            return ApiResponse<object>.Fail(403, "Access denied");
        if (message.SenderId == userId)
            return ApiResponse<object>.Ok(null, "Marked as read");

        var recipient = message.Recipients.FirstOrDefault(r => r.RecipientId == userId);
        if (recipient == null) // объявление: создаём отметку о прочтении
        {
            recipient = new MessageRecipient { MessageId = id, RecipientId = userId };
            await messages.AddRecipientAsync(recipient, ct);
        }

        if (!recipient.IsRead)
        {
            recipient.IsRead = true;
            recipient.ReadAt = DateTime.UtcNow;
            await messages.SaveChangesAsync(ct);
            await notifier.MessageReadAsync(message.SenderId, id, userId);
        }

        return ApiResponse<object>.Ok(null, "Marked as read");
    }

    public async Task<ApiResponse<object>> DeleteMessageAsync(string userId, Guid id, CancellationToken ct)
    {
        var message = await messages.GetByIdAsync(id, ct);
        if (message == null)
            return ApiResponse<object>.Fail(404, "Message not found");
        if (message.SenderId != userId)
            return ApiResponse<object>.Fail(403, "Only the sender can delete the message");

        message.IsDeleted = true;
        message.UpdatedAt = DateTime.UtcNow;
        audit.Add(userId, "DeleteMessage", "Message", id.ToString());
        await messages.SaveChangesAsync(ct);
        return ApiResponse<object>.Ok(null, "Message deleted");
    }
}
