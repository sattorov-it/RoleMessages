using System.Net;
using Application.Common;
using Application.DTOs;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Mappers;
using Application.Validators;
using Domain.Entities;

namespace Application.Services;

public class AttachmentService(
    IAttachmentRepository attachments,
    IMessageRepository messages,
    IReplyRepository replies,
    IFileStorage storage) : IAttachmentService
{
    private readonly IAttachmentRepository _attachments = attachments;
    private readonly IMessageRepository _messages = messages;
    private readonly IReplyRepository _replies = replies;
    private readonly IFileStorage _storage = storage;

    public async Task<ApiResponse<AttachmentDto>> UploadAsync(string userId, UploadFileDto dto, CancellationToken ct)
    {
        var errors = FileValidator.Validate(dto);
        if (errors.Count > 0)
            return new ApiResponse<AttachmentDto>(HttpStatusCode.BadRequest, "Validation failed") { Errors = errors };

        var (message, authorId) = await FindParentAsync(dto.MessageId, dto.ReplyId, ct);
        if (message == null)
            return new ApiResponse<AttachmentDto>(HttpStatusCode.NotFound, "Message or reply not found");
        if (!AccessRules.CanRead(message, userId) || authorId != userId)
            return new ApiResponse<AttachmentDto>(HttpStatusCode.Forbidden, "Only the author can attach files");

        var attachment = new Attachment
        {
            MessageId = dto.MessageId,
            ReplyId = dto.ReplyId,
            FileName = Path.GetFileName(dto.FileName),
            ContentType = dto.ContentType,
            FileSize = dto.FileSize,
            StorageKey = await _storage.SaveAsync(dto.Content, Path.GetExtension(dto.FileName).ToLowerInvariant(), ct)
        };

        await _attachments.AddAsync(attachment, ct);
        await _attachments.SaveChangesAsync(ct);
        return new ApiResponse<AttachmentDto>(HttpStatusCode.Created, "File uploaded", AttachmentMapper.ToDto(attachment));
    }

    public async Task<ApiResponse<DownloadFileDto>> DownloadAsync(string userId, Guid id, CancellationToken ct)
    {
        var attachment = await _attachments.GetByIdAsync(id, ct);
        if (attachment == null)
            return new ApiResponse<DownloadFileDto>(HttpStatusCode.NotFound, "File not found");

        var (message, _) = await FindParentAsync(attachment.MessageId, attachment.ReplyId, ct);
        if (message == null)
            return new ApiResponse<DownloadFileDto>(HttpStatusCode.NotFound, "File not found");
        if (!AccessRules.CanRead(message, userId))
            return new ApiResponse<DownloadFileDto>(HttpStatusCode.Forbidden, "Access denied");

        var content = _storage.Open(attachment.StorageKey);
        if (content == null)
            return new ApiResponse<DownloadFileDto>(HttpStatusCode.NotFound, "File not found");

        return new ApiResponse<DownloadFileDto>(HttpStatusCode.OK, "Success", new DownloadFileDto
        {
            FileName = attachment.FileName,
            ContentType = attachment.ContentType,
            Content = content
        });
    }

    public async Task<ApiResponse<object>> DeleteAsync(string userId, Guid id, CancellationToken ct)
    {
        var attachment = await _attachments.GetByIdAsync(id, ct);
        if (attachment == null)
            return new ApiResponse<object>(HttpStatusCode.NotFound, "File not found");

        var (message, authorId) = await FindParentAsync(attachment.MessageId, attachment.ReplyId, ct);
        if (message == null)
            return new ApiResponse<object>(HttpStatusCode.NotFound, "File not found");
        if (authorId != userId)
            return new ApiResponse<object>(HttpStatusCode.Forbidden, "Only the author can delete the file");

        _attachments.Remove(attachment);
        await _attachments.SaveChangesAsync(ct);
        _storage.Delete(attachment.StorageKey);
        return new ApiResponse<object>(HttpStatusCode.OK, "File deleted");
    }

    // Находит сообщение, к которому относится файл, и автора сообщения или ответа
    private async Task<(Message? Message, string AuthorId)> FindParentAsync(Guid? messageId, Guid? replyId, CancellationToken ct)
    {
        if (messageId != null)
        {
            var message = await _messages.GetByIdAsync(messageId.Value, ct);
            return (message, message?.SenderId ?? "");
        }

        var reply = await _replies.GetByIdAsync(replyId!.Value, ct);
        if (reply == null)
            return (null, "");

        return (await _messages.GetByIdAsync(reply.MessageId, ct), reply.SenderId);
    }
}
