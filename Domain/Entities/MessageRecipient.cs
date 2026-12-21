using Domain.Common;

namespace Domain.Entities;

public class MessageRecipient : BaseEntity
{
    public Guid MessageId { get; set; }
    public Message? Message { get; set; }
    public string RecipientId { get; set; } = string.Empty;
    public AppUser? Recipient { get; set; }
    public bool IsRead { get; set; }
    public DateTime? ReadAt { get; set; }
}
