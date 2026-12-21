using System.ComponentModel.DataAnnotations;
using Domain.Common;

namespace Domain.Entities;

public class MessageRecipient : BaseEntity
{
    public Guid MessageId { get; set; }
    public Message? Message { get; set; }
    [Required]
    public string RecipientId { get; set; } = null!;
    public AppUser? Recipient { get; set; }
    public bool IsRead { get; set; }
    public DateTime? ReadAt { get; set; }
}
