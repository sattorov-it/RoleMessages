using Application.Common;
using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IUserRepository
{
    Task<(List<AppUser> Items, int Total)> GetPageAsync(PageQuery query, bool onlyActive, CancellationToken ct);
    Task<AppUser?> GetByIdAsync(string id, CancellationToken ct);
    Task<List<string>> GetActiveIdsAsync(List<string> ids, CancellationToken ct);
    Task<List<string>> GetAllActiveIdsAsync(CancellationToken ct);
    // Сохраняет пользователя и делает старые токены недействительными
    Task ResetTokensAsync(AppUser user, CancellationToken ct);
    Task SaveChangesAsync(CancellationToken ct);
}
