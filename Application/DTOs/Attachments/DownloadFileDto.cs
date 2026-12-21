namespace Application.DTOs;

public class DownloadFileDto
{
    public string FileName { get; set; } = null!;
    public string ContentType { get; set; } = null!;
    public Stream Content { get; set; } = Stream.Null;
}
