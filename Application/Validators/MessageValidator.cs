using Application.DTOs.Messages;
using Application.DTOs.Replies;
using Domain.Enums;

namespace Application.Validators;

public static class MessageValidator
{
    public static List<string> Validate(CreateMessageDto dto)
    {
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(dto.Subject) || dto.Subject.Length > 200) errors.Add("Subject is required (max 200)");
        if (string.IsNullOrWhiteSpace(dto.Content) || dto.Content.Length > 5000) errors.Add("Content is required (max 5000)");
        if (!Enum.IsDefined(dto.MessageType)) errors.Add("MessageType is invalid");
        return errors;
    }
    
    public static List<string> Validate(CreateReplyDto dto)
    {
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(dto.Content) || dto.Content.Length > 5000) errors.Add("Content is required (max 5000)");
        return errors;
    }
}
