using Application.Common;
using Application.DTOs.Admin;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;

namespace Application.Services;

public class AdminService(IStatisticsRepository statistics, IAuditLogRepository audit, IStatisticsCache cache) : IAdminService
{
    public async Task<ApiResponse<StatisticsDto>> GetStatisticsAsync(CancellationToken ct)
    {
        var result = await cache.GetOrCreateAsync(() => statistics.GetAsync(ct));
        return ApiResponse<StatisticsDto>.Ok(result);
    }

    public async Task<ApiResponse<PagedResult<AuditLogDto>>> GetAuditLogsAsync(PageQuery query, CancellationToken ct)
    {
        var (items, total) = await audit.GetPageAsync(query, ct);
        var result = items.Select(a => new AuditLogDto
        {
            Id = a.Id,
            UserId = a.UserId,
            Action = a.Action,
            EntityName = a.EntityName,
            EntityId = a.EntityId,
            Details = a.Details,
            CreatedAt = a.CreatedAt
        }).ToList();
        return ApiResponse<PagedResult<AuditLogDto>>.Ok(query.ToResult(result, total));
    }
}
