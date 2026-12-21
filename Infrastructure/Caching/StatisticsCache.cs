using Application.DTOs.Admin;
using Application.Interfaces.Services;
using Microsoft.Extensions.Caching.Memory;

namespace Infrastructure.Caching;

public class StatisticsCache(IMemoryCache cache) : IStatisticsCache
{
    public async Task<StatisticsDto> GetOrCreateAsync(Func<Task<StatisticsDto>> factory)
    {
        var result = await cache.GetOrCreateAsync("statistics", entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(1);
            return factory();
        });
        return result!;
    }
}
