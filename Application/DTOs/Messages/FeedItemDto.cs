using Domain.Enums;

namespace Application.DTOs.Messages;

public class FeedItemDto
{
    public bool IsConfidential { get; set; }
    public string Title { get; set; } = string.Empty;
    
    // Для конфиденциального сообщения все поля ниже остаются null
    public Guid? Id { get; set; }
    public string? Content { get; set; }
    public string? SenderName { get; set; }
    public MessageType? MessageType { get; set; }
    public DateTime? CreatedAt { get; set; }
}
