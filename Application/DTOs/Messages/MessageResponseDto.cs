using Domain.Enums;

namespace Application.DTOs;

public class MessageResponseDto
{
    public Guid Id { get; set; }
    public string Subject { get; set; } = null!;
    public string Content { get; set; } = null!;
    public string SenderId { get; set; } = null!;
    public string SenderName { get; set; } = null!;
    public MessageType MessageType { get; set; }
    public MessageStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsRead { get; set; }
    public List<string> RecipientIds { get; set; } = new();
    public List<AttachmentDto> Attachments { get; set; } = new();
}
