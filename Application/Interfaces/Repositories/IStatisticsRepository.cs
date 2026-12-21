using Application.Common;

namespace Application.Interfaces.Repositories;

public interface IStatisticsRepository
{
    Task<Application.DTOs.Admin.StatisticsDto> GetAsync(CancellationToken ct);
}
