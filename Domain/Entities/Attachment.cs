using System.ComponentModel.DataAnnotations;
using Domain.Common;

namespace Domain.Entities;

public class Attachment : BaseEntity
{
    public Guid? MessageId { get; set; }
    public Message? Message { get; set; }
    public Guid? ReplyId { get; set; }
    public MessageReply? Reply { get; set; }
    [Required]
    [MaxLength(200)]
    public string FileName { get; set; } = null!;
    [Required]
    public string StorageKey { get; set; } = null!;
    [Required]
    public string ContentType { get; set; } = null!;
    public long FileSize { get; set; }
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
}
