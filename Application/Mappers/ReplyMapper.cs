using Application.DTOs;
using Domain.Entities;

namespace Application.Mappers;

public static class ReplyMapper
{
    public static ReplyDto ToDto(MessageReply reply) => new()
    {
        Id = reply.Id,
        MessageId = reply.MessageId,
        SenderId = reply.SenderId,
        SenderName = reply.Sender?.FullName ?? "",
        Content = reply.Content,
        CreatedAt = reply.CreatedAt,
        Attachments = reply.Attachments.Select(AttachmentMapper.ToDto).ToList()
    };
}
