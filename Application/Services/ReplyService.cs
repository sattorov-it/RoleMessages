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

public class ReplyService(
    IReplyRepository replies,
    IMessageRepository messages,
    IUserRepository users,
    INotificationRepository notifications,
    IFileStorage storage,
    IRealtimeNotifier notifier) : IReplyService
{
    private readonly IReplyRepository _replies = replies;
    private readonly IMessageRepository _messages = messages;
    private readonly IUserRepository _users = users;
    private readonly INotificationRepository _notifications = notifications;
    private readonly IFileStorage _storage = storage;
    private readonly IRealtimeNotifier _notifier = notifier;

    public async Task<ApiResponse<ReplyDto>> AddReplyAsync(string userId, Guid messageId, CreateReplyDto dto, CancellationToken ct)
    {
        var errors = MessageValidator.Validate(dto);
        if (errors.Count > 0)
            return new ApiResponse<ReplyDto>(HttpStatusCode.BadRequest, "Validation failed") { Errors = errors };

        var message = await _messages.GetByIdAsync(messageId, ct);
        if (message == null)
            return new ApiResponse<ReplyDto>(HttpStatusCode.NotFound, "Message not found");
        if (!AccessRules.CanRead(message, userId))
            return new ApiResponse<ReplyDto>(HttpStatusCode.Forbidden, "Access denied");

        var reply = new MessageReply { MessageId = messageId, SenderId = userId, Content = dto.Content.Trim() };

        // Об ответе на объявление сообщаем только автору
        var participants = new List<string> { message.SenderId };
        if (message.MessageType != MessageType.Announcement)
            participants.AddRange(message.Recipients.Select(r => r.RecipientId));
        var targets = await _users.GetActiveIdsAsync(participants.Where(id => id != userId).Distinct().ToList(), ct);

        var newNotifications = targets.Select(id => new Notification
        {
            UserId = id,
            MessageId = messageId,
            Title = "Новый ответ",
            Content = "Откройте, чтобы прочитать"
        }).ToList();

        await _replies.AddAsync(reply, ct);
        await _notifications.AddRangeAsync(newNotifications, ct);
        await _replies.SaveChangesAsync(ct);
        await _notifier.ReceiveNotificationsAsync(newNotifications);

        var saved = await _replies.GetByIdAsync(reply.Id, ct);
        return new ApiResponse<ReplyDto>(HttpStatusCode.Created, "Reply added", ReplyMapper.ToDto(saved!));
    }

    public async Task<ApiResponse<PagedResult<ReplyDto>>> GetRepliesAsync(string userId, Guid messageId, PageQuery query, CancellationToken ct)
    {
        var message = await _messages.GetByIdAsync(messageId, ct);
        if (message == null)
            return new ApiResponse<PagedResult<ReplyDto>>(HttpStatusCode.NotFound, "Message not found");
        if (!AccessRules.CanRead(message, userId))
            return new ApiResponse<PagedResult<ReplyDto>>(HttpStatusCode.Forbidden, "Access denied");

        var (items, total) = await _replies.GetByMessageAsync(messageId, query, ct);
        return new ApiResponse<PagedResult<ReplyDto>>(HttpStatusCode.OK, "Success", query.ToResult(items.Select(ReplyMapper.ToDto).ToList(), total));
    }

    public async Task<ApiResponse<object>> DeleteReplyAsync(string userId, Guid id, CancellationToken ct)
    {
        var reply = await _replies.GetByIdAsync(id, ct);
        if (reply == null || reply.Message!.IsDeleted)
            return new ApiResponse<object>(HttpStatusCode.NotFound, "Reply not found");
        if (reply.SenderId != userId)
            return new ApiResponse<object>(HttpStatusCode.Forbidden, "Only the author can delete the reply");

        var files = reply.Attachments.Select(a => a.StorageKey).ToList();
        _replies.Remove(reply);
        await _replies.SaveChangesAsync(ct);
        files.ForEach(_storage.Delete);
        return new ApiResponse<object>(HttpStatusCode.OK, "Reply deleted");
    }
}
