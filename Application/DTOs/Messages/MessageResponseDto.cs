using Application.DTOs.Attachments;
using Domain.Enums;

namespace Application.DTOs.Messages;

public class MessageResponseDto
{
    public Guid Id { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string SenderId { get; set; } = string.Empty;
    public string SenderName { get; set; } = string.Empty;
    public MessageType MessageType { get; set; }
    public MessageStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsRead { get; set; }
    public List<string> RecipientIds { get; set; } = new();
    public List<AttachmentDto> Attachments { get; set; } = new();
}
