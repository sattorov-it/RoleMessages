namespace Application.DTOs;

public class NotificationDto
{
    public Guid Id { get; set; }
    public Guid? MessageId { get; set; }
    public string Title { get; set; } = null!;
    public string Content { get; set; } = null!;
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
}
