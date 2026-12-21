using Application.Common;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class AuditLogRepository(ApplicationDbContext context) : IAuditLogRepository
{
    private readonly ApplicationDbContext _context = context;

    public void Add(string userId, string action, string entityName, string entityId, string details = "")
    {
        _context.AuditLogs.Add(new AuditLog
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
        var total = await _context.AuditLogs.CountAsync(ct);
        var items = await _context.AuditLogs.AsNoTracking().OrderByDescending(a => a.CreatedAt).Skip(query.Skip).Take(query.PageSize).ToListAsync(ct);
        return (items, total);
    }
}
