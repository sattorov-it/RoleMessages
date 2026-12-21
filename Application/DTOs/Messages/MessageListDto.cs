using Domain.Enums;

namespace Application.DTOs.Messages;

public class MessageListDto
{
    public Guid Id { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string SenderName { get; set; } = string.Empty;
    public MessageType MessageType { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsRead { get; set; }
}
