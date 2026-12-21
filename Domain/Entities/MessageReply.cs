using System.ComponentModel.DataAnnotations;
using Domain.Common;

namespace Domain.Entities;

public class MessageReply : BaseEntity
{
    public Guid MessageId { get; set; }
    public Message? Message { get; set; }
    [Required]
    public string SenderId { get; set; } = null!;
    public AppUser? Sender { get; set; }
    [Required]
    [MaxLength(5000)]
    public string Content { get; set; } = null!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<Attachment> Attachments { get; set; } = new();
}
