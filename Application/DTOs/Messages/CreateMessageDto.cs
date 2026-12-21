using Domain.Enums;

namespace Application.DTOs.Messages;

public class CreateMessageDto
{
    public string Subject { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public MessageType MessageType { get; set; }
    public List<string> RecipientIds { get; set; } = new();
}
