using Application.Common;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class MessageRepository(ApplicationDbContext db) : IMessageRepository
{
    public async Task AddAsync(Message message, CancellationToken ct) => await db.Messages.AddAsync(message, ct);
    
    // С отслеживанием: сообщение может меняться (удаление, отметка о прочтении)
    public Task<Message?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        return db.Messages
            .Include(m => m.Sender)
            .Include(m => m.Recipients)
            .Include(m => m.Attachments)
            .FirstOrDefaultAsync(m => m.Id == id, ct);
    }
    
    public Task<(List<Message> Items, int Total)> GetFeedAsync(PageQuery query, CancellationToken ct)
    {
        return ToPageAsync(db.Messages, query, ct);
    }
    
    public Task<(List<Message> Items, int Total)> GetMyAsync(string userId, PageQuery query, CancellationToken ct)
    {
        var source = db.Messages.Where(m => m.SenderId == userId
            || (m.MessageType != MessageType.Announcement && m.Recipients.Any(r => r.RecipientId == userId)));
        return ToPageAsync(source, query, ct);
    }
    
    public Task<(List<Message> Items, int Total)> GetInboxAsync(string userId, PageQuery query, CancellationToken ct)
    {
        var source = db.Messages.Where(m => m.MessageType != MessageType.Announcement
            && m.Recipients.Any(r => r.RecipientId == userId));
        return ToPageAsync(source, query, ct);
    }
    
    public Task<(List<Message> Items, int Total)> GetSentAsync(string userId, PageQuery query, CancellationToken ct)
    {
        return ToPageAsync(db.Messages.Where(m => m.SenderId == userId), query, ct);
    }
    
    public async Task AddRecipientAsync(MessageRecipient recipient, CancellationToken ct) => await db.MessageRecipients.AddAsync(recipient, ct);
    
    public Task SaveChangesAsync(CancellationToken ct) => db.SaveChangesAsync(ct);
    
    private static async Task<(List<Message> Items, int Total)> ToPageAsync(IQueryable<Message> source, PageQuery query, CancellationToken ct)
    {
        var total = await source.CountAsync(ct);
        var items = await source.AsNoTracking()
            .Include(m => m.Sender)
            .Include(m => m.Recipients)
            .OrderByDescending(m => m.CreatedAt)
            .Skip(query.Skip)
            .Take(query.PageSize)
            .ToListAsync(ct);
        return (items, total);
    }
}
