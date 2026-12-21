using Domain.Common;

namespace Domain.Entities;

public class MessageReply : BaseEntity
{
    public Guid MessageId { get; set; }
    public Message? Message { get; set; }
    public string SenderId { get; set; } = string.Empty;
    public AppUser? Sender { get; set; }
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<Attachment> Attachments { get; set; } = new();
}
