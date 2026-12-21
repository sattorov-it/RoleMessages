using System.Net;
using Application.Common;
using Application.DTOs;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Mappers;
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
    private readonly IMessageRepository _messages = messages;
    private readonly IUserRepository _users = users;
    private readonly INotificationRepository _notifications = notifications;
    private readonly IAuditLogRepository _audit = audit;
    private readonly IRealtimeNotifier _notifier = notifier;

    public async Task<ApiResponse<MessageResponseDto>> CreateMessageAsync(string userId, CreateMessageDto dto, CancellationToken ct)
    {
        var errors = MessageValidator.Validate(dto);
        if (errors.Count > 0)
            return new ApiResponse<MessageResponseDto>(HttpStatusCode.BadRequest, "Validation failed") { Errors = errors };

        var recipientIds = new List<string>();
        if (dto.MessageType != MessageType.Announcement)
        {
            recipientIds = (dto.RecipientIds ?? new()).Distinct().Where(id => id != userId).ToList();
            var minimum = dto.MessageType == MessageType.Group ? 2 : 1;
            if (recipientIds.Count < minimum)
                return new ApiResponse<MessageResponseDto>(HttpStatusCode.BadRequest, $"At least {minimum} recipient(s) required");

            var activeIds = await _users.GetActiveIdsAsync(recipientIds, ct);
            if (activeIds.Count != recipientIds.Count)
                return new ApiResponse<MessageResponseDto>(HttpStatusCode.BadRequest, "Some recipients do not exist or are blocked");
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
            ? (await _users.GetAllActiveIdsAsync(ct)).Where(id => id != userId).ToList()
            : recipientIds;

        var newNotifications = targets.Select(id => new Notification
        {
            UserId = id,
            MessageId = message.Id,
            Title = dto.MessageType == MessageType.Announcement ? "Новое объявление" : "Новое сообщение",
            Content = "Откройте, чтобы прочитать" // текст сообщения в уведомление не кладём
        }).ToList();

        await _messages.AddAsync(message, ct);
        await _notifications.AddRangeAsync(newNotifications, ct);
        // Один SaveChanges = одна транзакция: сообщение, получатели и уведомления
        await _messages.SaveChangesAsync(ct);

        var saved = await _messages.GetByIdAsync(message.Id, ct);
        var result = MessageMapper.ToDto(saved!, userId);

        var pushed = MessageMapper.ToDto(saved!, userId);
        pushed.IsRead = false;
        await _notifier.ReceiveMessageAsync(targets, pushed);
        await _notifier.ReceiveNotificationsAsync(newNotifications);

        return new ApiResponse<MessageResponseDto>(HttpStatusCode.Created, "Message created successfully", result);
    }

    public async Task<ApiResponse<PagedResult<FeedItemDto>>> GetFeedAsync(string userId, PageQuery query, CancellationToken ct)
    {
        var (items, total) = await _messages.GetFeedAsync(query, ct);
        var feed = items.Select(message => ToFeedItem(message, userId)).ToList();
        return new ApiResponse<PagedResult<FeedItemDto>>(HttpStatusCode.OK, "Success", query.ToResult(feed, total));
    }

    private static FeedItemDto ToFeedItem(Message message, string userId)
    {
        if (!AccessRules.CanRead(message, userId))
            return new FeedItemDto { IsConfidential = true, Title = "Конфиденциальное сообщение" };

        return MessageMapper.ToFeedItem(message);
    }

    public async Task<ApiResponse<MessageResponseDto>> GetMessageByIdAsync(string userId, Guid id, CancellationToken ct)
    {
        var message = await _messages.GetByIdAsync(id, ct);
        if (message == null)
            return new ApiResponse<MessageResponseDto>(HttpStatusCode.NotFound, "Message not found");
        if (!AccessRules.CanRead(message, userId))
            return new ApiResponse<MessageResponseDto>(HttpStatusCode.Forbidden, "Access denied");

        return new ApiResponse<MessageResponseDto>(HttpStatusCode.OK, "Success", MessageMapper.ToDto(message, userId));
    }

    public async Task<ApiResponse<PagedResult<MessageListDto>>> GetMyMessagesAsync(string userId, PageQuery query, CancellationToken ct)
    {
        return ToList(await _messages.GetMyAsync(userId, query, ct), userId, query);
    }

    public async Task<ApiResponse<PagedResult<MessageListDto>>> GetInboxAsync(string userId, PageQuery query, CancellationToken ct)
    {
        return ToList(await _messages.GetInboxAsync(userId, query, ct), userId, query);
    }

    public async Task<ApiResponse<PagedResult<MessageListDto>>> GetSentMessagesAsync(string userId, PageQuery query, CancellationToken ct)
    {
        return ToList(await _messages.GetSentAsync(userId, query, ct), userId, query);
    }

    private static ApiResponse<PagedResult<MessageListDto>> ToList((List<Message> Items, int Total) page, string userId, PageQuery query)
    {
        var items = page.Items.Select(m => MessageMapper.ToListDto(m, userId)).ToList();
        return new ApiResponse<PagedResult<MessageListDto>>(HttpStatusCode.OK, "Success", query.ToResult(items, page.Total));
    }

    public async Task<ApiResponse<object>> MarkAsReadAsync(string userId, Guid id, CancellationToken ct)
    {
        var message = await _messages.GetByIdAsync(id, ct);
        if (message == null)
            return new ApiResponse<object>(HttpStatusCode.NotFound, "Message not found");
        if (!AccessRules.CanRead(message, userId))
            return new ApiResponse<object>(HttpStatusCode.Forbidden, "Access denied");
        if (message.SenderId == userId)
            return new ApiResponse<object>(HttpStatusCode.OK, "Marked as read");

        var recipient = message.Recipients.FirstOrDefault(r => r.RecipientId == userId);
        if (recipient == null) // объявление: создаём отметку о прочтении
        {
            recipient = new MessageRecipient { MessageId = id, RecipientId = userId };
            await _messages.AddRecipientAsync(recipient, ct);
        }

        if (!recipient.IsRead)
        {
            recipient.IsRead = true;
            recipient.ReadAt = DateTime.UtcNow;
            await _messages.SaveChangesAsync(ct);
            await _notifier.MessageReadAsync(message.SenderId, id, userId);
        }

        return new ApiResponse<object>(HttpStatusCode.OK, "Marked as read");
    }

    public async Task<ApiResponse<object>> DeleteMessageAsync(string userId, Guid id, CancellationToken ct)
    {
        var message = await _messages.GetByIdAsync(id, ct);
        if (message == null)
            return new ApiResponse<object>(HttpStatusCode.NotFound, "Message not found");
        if (message.SenderId != userId)
            return new ApiResponse<object>(HttpStatusCode.Forbidden, "Only the sender can delete the message");

        message.IsDeleted = true;
        message.UpdatedAt = DateTime.UtcNow;
        _audit.Add(userId, "DeleteMessage", "Message", id.ToString());
        await _messages.SaveChangesAsync(ct);
        return new ApiResponse<object>(HttpStatusCode.OK, "Message deleted");
    }
}
