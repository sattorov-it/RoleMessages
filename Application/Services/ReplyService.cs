using Application.Common;
using Application.DTOs.Replies;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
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
    public async Task<ApiResponse<ReplyDto>> AddReplyAsync(string userId, Guid messageId, CreateReplyDto dto, CancellationToken ct)
    {
        var errors = MessageValidator.Validate(dto);
        if (errors.Count > 0)
            return ApiResponse<ReplyDto>.Fail(400, "Validation failed", errors);

        var message = await messages.GetByIdAsync(messageId, ct);
        if (message == null)
            return ApiResponse<ReplyDto>.Fail(404, "Message not found");
        if (!AccessRules.CanRead(message, userId))
            return ApiResponse<ReplyDto>.Fail(403, "Access denied");

        var reply = new MessageReply { MessageId = messageId, SenderId = userId, Content = dto.Content.Trim() };

        // Об ответе на объявление сообщаем только автору
        var participants = new List<string> { message.SenderId };
        if (message.MessageType != MessageType.Announcement)
            participants.AddRange(message.Recipients.Select(r => r.RecipientId));
        var targets = await users.GetActiveIdsAsync(participants.Where(id => id != userId).Distinct().ToList(), ct);

        var newNotifications = targets.Select(id => new Notification
        {
            UserId = id,
            MessageId = messageId,
            Title = "Новый ответ",
            Content = "Откройте, чтобы прочитать"
        }).ToList();

        await replies.AddAsync(reply, ct);
        await notifications.AddRangeAsync(newNotifications, ct);
        await replies.SaveChangesAsync(ct);
        await notifier.ReceiveNotificationsAsync(newNotifications);

        var saved = await replies.GetByIdAsync(reply.Id, ct);
        return ApiResponse<ReplyDto>.Ok(Mapper.ToDto(saved!), "Reply added", 201);
    }

    public async Task<ApiResponse<PagedResult<ReplyDto>>> GetRepliesAsync(string userId, Guid messageId, PageQuery query, CancellationToken ct)
    {
        var message = await messages.GetByIdAsync(messageId, ct);
        if (message == null)
            return ApiResponse<PagedResult<ReplyDto>>.Fail(404, "Message not found");
        if (!AccessRules.CanRead(message, userId))
            return ApiResponse<PagedResult<ReplyDto>>.Fail(403, "Access denied");

        var (items, total) = await replies.GetByMessageAsync(messageId, query, ct);
        return ApiResponse<PagedResult<ReplyDto>>.Ok(query.ToResult(items.Select(Mapper.ToDto).ToList(), total));
    }

    public async Task<ApiResponse<object>> DeleteReplyAsync(string userId, Guid id, CancellationToken ct)
    {
        var reply = await replies.GetByIdAsync(id, ct);
        if (reply == null || reply.Message!.IsDeleted)
            return ApiResponse<object>.Fail(404, "Reply not found");
        if (reply.SenderId != userId)
            return ApiResponse<object>.Fail(403, "Only the author can delete the reply");

        var files = reply.Attachments.Select(a => a.StorageKey).ToList();
        replies.Remove(reply);
        await replies.SaveChangesAsync(ct);
        files.ForEach(storage.Delete);
        return ApiResponse<object>.Ok(null, "Reply deleted");
    }
}
