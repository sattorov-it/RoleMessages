using Application.Common;
using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IAuditLogRepository
{
    // Только добавляет в контекст, сохраняется вместе с основным действием
    void Add(string userId, string action, string entityName, string entityId, string details = "");
    Task<(List<AuditLog> Items, int Total)> GetPageAsync(PageQuery query, CancellationToken ct);
}
