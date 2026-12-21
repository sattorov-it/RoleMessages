using Application.Common;
using Application.DTOs;

namespace Application.Interfaces.Services;

public interface IAdminService
{
    Task<ApiResponse<StatisticsDto>> GetStatisticsAsync(CancellationToken ct);
    Task<ApiResponse<PagedResult<AuditLogDto>>> GetAuditLogsAsync(PageQuery query, CancellationToken ct);
}
