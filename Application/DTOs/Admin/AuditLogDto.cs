namespace Application.DTOs;

public class AuditLogDto
{
    public Guid Id { get; set; }
    public string UserId { get; set; } = null!;
    public string Action { get; set; } = null!;
    public string EntityName { get; set; } = null!;
    public string EntityId { get; set; } = null!;
    public string Details { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
}
