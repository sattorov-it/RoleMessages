using Application.Common;
using Application.DTOs;

namespace Application.Interfaces.Repositories;

public interface IStatisticsRepository
{
    Task<StatisticsDto> GetAsync(CancellationToken ct);
}
