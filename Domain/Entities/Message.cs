using Domain.Common;
using Domain.Enums;
using Domain.Interfaces;

namespace Domain.Entities;

public class Message : BaseEntity, ISoftDelete
{
    public string SenderId { get; set; } = string.Empty;
    public AppUser? Sender { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public MessageType MessageType { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }

    public List<MessageRecipient> Recipients { get; set; } = new();
    public List<MessageReply> Replies { get; set; } = new();
    public List<Attachment> Attachments { get; set; } = new();
}
