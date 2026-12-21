using Application.DTOs;
using Domain.Entities;

namespace Application.Mappers;

public static class AttachmentMapper
{
    public static AttachmentDto ToDto(Attachment attachment) => new()
    {
        Id = attachment.Id,
        FileName = attachment.FileName,
        ContentType = attachment.ContentType,
        FileSize = attachment.FileSize,
        UploadedAt = attachment.UploadedAt
    };
}
