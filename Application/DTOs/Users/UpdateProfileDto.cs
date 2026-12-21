using System.ComponentModel.DataAnnotations;
namespace Application.DTOs;

public class UpdateProfileDto
{
    [Required]
    [MaxLength(50)]
    public string FirstName { get; set; } = null!;
    [Required]
    [MaxLength(50)]
    public string LastName { get; set; } = null!;
}
