using Application.DTOs.Admin;

namespace Application.Interfaces.Services;

public interface IStatisticsCache
{
    Task<StatisticsDto> GetOrCreateAsync(Func<Task<StatisticsDto>> factory);
}
