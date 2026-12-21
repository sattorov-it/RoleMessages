using Application.Common;
using Application.DTOs.Attachments;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Validators;
using Domain.Entities;

namespace Application.Services;

public class AttachmentService(
    IAttachmentRepository attachments,
    IMessageRepository messages,
    IReplyRepository replies,
    IFileStorage storage) : IAttachmentService
{
    public async Task<ApiResponse<AttachmentDto>> UploadAsync(string userId, UploadFileDto dto, CancellationToken ct)
    {
        var errors = FileValidator.Validate(dto);
        if (errors.Count > 0)
            return ApiResponse<AttachmentDto>.Fail(400, "Validation failed", errors);

        var (message, authorId) = await FindParentAsync(dto.MessageId, dto.ReplyId, ct);
        if (message == null)
            return ApiResponse<AttachmentDto>.Fail(404, "Message or reply not found");
        if (!AccessRules.CanRead(message, userId) || authorId != userId)
            return ApiResponse<AttachmentDto>.Fail(403, "Only the author can attach files");

        var attachment = new Attachment
        {
            MessageId = dto.MessageId,
            ReplyId = dto.ReplyId,
            FileName = Path.GetFileName(dto.FileName),
            ContentType = dto.ContentType,
            FileSize = dto.FileSize,
            StorageKey = await storage.SaveAsync(dto.Content, Path.GetExtension(dto.FileName).ToLowerInvariant(), ct)
        };

        await attachments.AddAsync(attachment, ct);
        await attachments.SaveChangesAsync(ct);
        return ApiResponse<AttachmentDto>.Ok(Mapper.ToDto(attachment), "File uploaded", 201);
    }

    public async Task<ApiResponse<DownloadFileDto>> DownloadAsync(string userId, Guid id, CancellationToken ct)
    {
        var attachment = await attachments.GetByIdAsync(id, ct);
        if (attachment == null)
            return ApiResponse<DownloadFileDto>.Fail(404, "File not found");

        var (message, _) = await FindParentAsync(attachment.MessageId, attachment.ReplyId, ct);
        if (message == null)
            return ApiResponse<DownloadFileDto>.Fail(404, "File not found");
        if (!AccessRules.CanRead(message, userId))
            return ApiResponse<DownloadFileDto>.Fail(403, "Access denied");

        var content = storage.Open(attachment.StorageKey);
        if (content == null)
            return ApiResponse<DownloadFileDto>.Fail(404, "File not found");

        return ApiResponse<DownloadFileDto>.Ok(new DownloadFileDto
        {
            FileName = attachment.FileName,
            ContentType = attachment.ContentType,
            Content = content
        });
    }

    public async Task<ApiResponse<object>> DeleteAsync(string userId, Guid id, CancellationToken ct)
    {
        var attachment = await attachments.GetByIdAsync(id, ct);
        if (attachment == null)
            return ApiResponse<object>.Fail(404, "File not found");

        var (message, authorId) = await FindParentAsync(attachment.MessageId, attachment.ReplyId, ct);
        if (message == null)
            return ApiResponse<object>.Fail(404, "File not found");
        if (authorId != userId)
            return ApiResponse<object>.Fail(403, "Only the author can delete the file");

        attachments.Remove(attachment);
        await attachments.SaveChangesAsync(ct);
        storage.Delete(attachment.StorageKey);
        return ApiResponse<object>.Ok(null, "File deleted");
    }

    // Находит сообщение, к которому относится файл, и автора сообщения или ответа
    private async Task<(Message? Message, string AuthorId)> FindParentAsync(Guid? messageId, Guid? replyId, CancellationToken ct)
    {
        if (messageId != null)
        {
            var message = await messages.GetByIdAsync(messageId.Value, ct);
            return (message, message?.SenderId ?? "");
        }

        var reply = await replies.GetByIdAsync(replyId!.Value, ct);
        if (reply == null)
            return (null, "");

        return (await messages.GetByIdAsync(reply.MessageId, ct), reply.SenderId);
    }
}
