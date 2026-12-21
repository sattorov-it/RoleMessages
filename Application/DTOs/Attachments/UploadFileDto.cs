namespace Application.DTOs.Attachments;

public class UploadFileDto
{
    public Guid? MessageId { get; set; }
    public Guid? ReplyId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public Stream Content { get; set; } = Stream.Null;
}
