using Domain.Common;

namespace Domain.Entities;

public class Attachment : BaseEntity
{
    public Guid? MessageId { get; set; }
    public Message? Message { get; set; }
    public Guid? ReplyId { get; set; }
    public MessageReply? Reply { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string StorageKey { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
}
