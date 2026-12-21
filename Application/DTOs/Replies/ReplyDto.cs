namespace Application.DTOs;

public class ReplyDto
{
    public Guid Id { get; set; }
    public Guid MessageId { get; set; }
    public string SenderId { get; set; } = null!;
    public string SenderName { get; set; } = null!;
    public string Content { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public List<AttachmentDto> Attachments { get; set; } = new();
}
