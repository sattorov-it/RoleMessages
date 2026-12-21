using System.Net;
using Application.Common;
using Application.DTOs;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Mappers;

namespace Application.Services;

public class AdminService(
    IStatisticsRepository statistics,
    IAuditLogRepository audit,
    IStatisticsCache cache) : IAdminService
{
    private readonly IStatisticsRepository _statistics = statistics;
    private readonly IAuditLogRepository _audit = audit;
    private readonly IStatisticsCache _cache = cache;

    public async Task<ApiResponse<StatisticsDto>> GetStatisticsAsync(CancellationToken ct)
    {
        var result = await _cache.GetOrCreateAsync(() => _statistics.GetAsync(ct));
        return new ApiResponse<StatisticsDto>(HttpStatusCode.OK, "Success", result);
    }

    public async Task<ApiResponse<PagedResult<AuditLogDto>>> GetAuditLogsAsync(PageQuery query, CancellationToken ct)
    {
        var (items, total) = await _audit.GetPageAsync(query, ct);
        var result = items.Select(AuditLogMapper.ToDto).ToList();
        return new ApiResponse<PagedResult<AuditLogDto>>(HttpStatusCode.OK, "Success", query.ToResult(result, total));
    }
}
