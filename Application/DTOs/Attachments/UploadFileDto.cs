namespace Application.DTOs;

public class UploadFileDto
{
    public Guid? MessageId { get; set; }
    public Guid? ReplyId { get; set; }
    public string FileName { get; set; } = null!;
    public string ContentType { get; set; } = null!;
    public long FileSize { get; set; }
    public Stream Content { get; set; } = Stream.Null;
}
