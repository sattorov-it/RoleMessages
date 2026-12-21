using Application.DTOs.Attachments;

namespace Application.Validators;

public static class FileValidator
{
    public const long MaxSize = 10 * 1024 * 1024;
    
    private static readonly Dictionary<string, string> AllowedTypes = new()
    {
        { ".jpg", "image/jpeg" },
        { ".jpeg", "image/jpeg" },
        { ".png", "image/png" },
        { ".pdf", "application/pdf" },
        { ".txt", "text/plain" },
        { ".docx", "application/vnd.openxmlformats-officedocument.wordprocessingml.document" },
        { ".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" }
    };
    
    public static List<string> Validate(UploadFileDto dto)
    {
        var errors = new List<string>();
        var extension = Path.GetExtension(dto.FileName).ToLowerInvariant();
    
        if ((dto.MessageId == null) == (dto.ReplyId == null)) errors.Add("Specify MessageId or ReplyId");
        if (dto.FileSize <= 0 || dto.FileSize > MaxSize) errors.Add("File size must be from 1 byte to 10 MB");
        if (!AllowedTypes.TryGetValue(extension, out var type) || type != dto.ContentType) errors.Add("File type is not allowed");
        if (dto.FileName.Length > 200) errors.Add("File name is too long");
        return errors;
    }
}
