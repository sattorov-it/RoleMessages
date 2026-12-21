using System.ComponentModel.DataAnnotations;
using Domain.Common;

namespace Domain.Entities;

public class AuditLog : BaseEntity
{
    [Required]
    public string UserId { get; set; } = null!;
    [Required]
    public string Action { get; set; } = null!;
    [Required]
    public string EntityName { get; set; } = null!;
    [Required]
    public string EntityId { get; set; } = null!;
    [Required]
    public string Details { get; set; } = null!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
