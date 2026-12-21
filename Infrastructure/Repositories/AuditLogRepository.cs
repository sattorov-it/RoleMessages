using Application.Common;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class AuditLogRepository(ApplicationDbContext db) : IAuditLogRepository
{
    public void Add(string userId, string action, string entityName, string entityId, string details = "")
    {
        db.AuditLogs.Add(new AuditLog
        {
            UserId = userId,
            Action = action,
            EntityName = entityName,
            EntityId = entityId,
            Details = details
        });
    }
    
    public async Task<(List<AuditLog> Items, int Total)> GetPageAsync(PageQuery query, CancellationToken ct)
    {
        var total = await db.AuditLogs.CountAsync(ct);
        var items = await db.AuditLogs.AsNoTracking().OrderByDescending(a => a.CreatedAt).Skip(query.Skip).Take(query.PageSize).ToListAsync(ct);
        return (items, total);
    }
}
