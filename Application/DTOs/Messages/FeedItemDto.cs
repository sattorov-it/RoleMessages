using Domain.Enums;

namespace Application.DTOs;

public class FeedItemDto
{
    public bool IsConfidential { get; set; }
    public string Title { get; set; } = null!;
    
    // Для конфиденциального сообщения все поля ниже остаются null
    public Guid? Id { get; set; }
    public string? Content { get; set; }
    public string? SenderName { get; set; }
    public MessageType? MessageType { get; set; }
    public DateTime? CreatedAt { get; set; }
}
