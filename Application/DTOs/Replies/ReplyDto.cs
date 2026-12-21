using Application.DTOs.Attachments;

namespace Application.DTOs.Replies;

public class ReplyDto
{
    public Guid Id { get; set; }
    public Guid MessageId { get; set; }
    public string SenderId { get; set; } = string.Empty;
    public string SenderName { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public List<AttachmentDto> Attachments { get; set; } = new();
}
