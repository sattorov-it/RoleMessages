using System.ComponentModel.DataAnnotations;
namespace Application.DTOs;

public class RegisterDto
{
    [Required]
    [MaxLength(50)]
    public string FirstName { get; set; } = null!;
    [Required]
    [MaxLength(50)]
    public string LastName { get; set; } = null!;
    [Required]
    public string Phone { get; set; } = null!;
    // email необязателен, на него приходит письмо о регистрации
    public string? Email { get; set; }
    [Required]
    public string Password { get; set; } = null!;
}
