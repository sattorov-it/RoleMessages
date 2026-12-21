using System.ComponentModel.DataAnnotations;
using Domain.Common;
using Domain.Enums;
using Domain.Interfaces;

namespace Domain.Entities;

public class Message : BaseEntity, ISoftDelete
{
    [Required]
    public string SenderId { get; set; } = null!;
    public AppUser? Sender { get; set; }
    [Required]
    [MaxLength(200)]
    public string Subject { get; set; } = null!;
    [Required]
    [MaxLength(5000)]
    public string Content { get; set; } = null!;
    public MessageType MessageType { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }

    public List<MessageRecipient> Recipients { get; set; } = new();
    public List<MessageReply> Replies { get; set; } = new();
    public List<Attachment> Attachments { get; set; } = new();
}
