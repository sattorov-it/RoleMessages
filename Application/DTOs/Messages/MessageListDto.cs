using Domain.Enums;

namespace Application.DTOs;

public class MessageListDto
{
    public Guid Id { get; set; }
    public string Subject { get; set; } = null!;
    public string SenderName { get; set; } = null!;
    public MessageType MessageType { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsRead { get; set; }
}
