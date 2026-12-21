using System.ComponentModel.DataAnnotations;
using Domain.Common;

namespace Domain.Entities;

public class Notification : BaseEntity
{
    [Required]
    public string UserId { get; set; } = null!;
    public AppUser? User { get; set; }
    public Guid? MessageId { get; set; }
    [Required]
    public string Title { get; set; } = null!;
    [Required]
    public string Content { get; set; } = null!;
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
