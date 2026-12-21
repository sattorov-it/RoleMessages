using Application.DTOs.Admin;
using Application.Interfaces.Repositories;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class StatisticsRepository(ApplicationDbContext db) : IStatisticsRepository
{
    public async Task<StatisticsDto> GetAsync(CancellationToken ct)
    {
        return new StatisticsDto
        {
            UsersCount = await db.Users.CountAsync(ct),
            BlockedUsersCount = await db.Users.CountAsync(u => u.IsBlocked, ct),
            MessagesCount = await db.Messages.CountAsync(ct),
            RepliesCount = await db.MessageReplies.CountAsync(ct),
            AttachmentsCount = await db.Attachments.CountAsync(ct)
        };
    }
}
