using Application.Common;
using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IMessageRepository
{
    Task AddAsync(Message message, CancellationToken ct);
    Task<Message?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<(List<Message> Items, int Total)> GetFeedAsync(PageQuery query, CancellationToken ct);
    Task<(List<Message> Items, int Total)> GetMyAsync(string userId, PageQuery query, CancellationToken ct);
    Task<(List<Message> Items, int Total)> GetInboxAsync(string userId, PageQuery query, CancellationToken ct);
    Task<(List<Message> Items, int Total)> GetSentAsync(string userId, PageQuery query, CancellationToken ct);
    Task AddRecipientAsync(MessageRecipient recipient, CancellationToken ct);
    Task SaveChangesAsync(CancellationToken ct);
}
