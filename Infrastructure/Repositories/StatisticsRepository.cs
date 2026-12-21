using Application.DTOs;
using Application.Interfaces.Repositories;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class StatisticsRepository(ApplicationDbContext context) : IStatisticsRepository
{
    private readonly ApplicationDbContext _context = context;

    public async Task<StatisticsDto> GetAsync(CancellationToken ct)
    {
        return new StatisticsDto
        {
            UsersCount = await _context.Users.CountAsync(ct),
            BlockedUsersCount = await _context.Users.CountAsync(u => u.IsBlocked, ct),
            MessagesCount = await _context.Messages.CountAsync(ct),
            RepliesCount = await _context.MessageReplies.CountAsync(ct),
            AttachmentsCount = await _context.Attachments.CountAsync(ct)
        };
    }
}
