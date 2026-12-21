using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Application.DTOs;

public class CreateMessageDto
{
    [Required]
    [MaxLength(200)]
    public string Subject { get; set; } = null!;
    [Required]
    [MaxLength(5000)]
    public string Content { get; set; } = null!;
    public MessageType MessageType { get; set; }
    public List<string> RecipientIds { get; set; } = new();
}
