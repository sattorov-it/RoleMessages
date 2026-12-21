using Application.Common;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class ReplyRepository(ApplicationDbContext context) : IReplyRepository
{
    private readonly ApplicationDbContext _context = context;

    public async Task AddAsync(MessageReply reply, CancellationToken ct)
    {
        await _context.MessageReplies.AddAsync(reply, ct);
    }

    public async Task<MessageReply?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        // Фильтр отключён, чтобы сервис сам проверил IsDeleted у сообщения
        return await _context.MessageReplies
            .IgnoreQueryFilters()
            .Include(r => r.Message)
            .Include(r => r.Sender)
            .Include(r => r.Attachments)
            .FirstOrDefaultAsync(r => r.Id == id, ct);
    }

    public async Task<(List<MessageReply> Items, int Total)> GetByMessageAsync(Guid messageId, PageQuery query, CancellationToken ct)
    {
        var source = _context.MessageReplies.AsNoTracking().Where(r => r.MessageId == messageId);
        var total = await source.CountAsync(ct);
        var items = await source
            .Include(r => r.Sender)
            .Include(r => r.Attachments)
            .OrderBy(r => r.CreatedAt)
            .Skip(query.Skip)
            .Take(query.PageSize)
            .ToListAsync(ct);
        return (items, total);
    }

    public void Remove(MessageReply reply)
    {
        _context.MessageReplies.Remove(reply);
    }

    public async Task SaveChangesAsync(CancellationToken ct)
    {
        await _context.SaveChangesAsync(ct);
    }
}
