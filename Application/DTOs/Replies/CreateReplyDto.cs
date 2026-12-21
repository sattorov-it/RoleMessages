using System.ComponentModel.DataAnnotations;
namespace Application.DTOs;

public class CreateReplyDto
{
    [Required]
    [MaxLength(5000)]
    public string Content { get; set; } = null!;
}
