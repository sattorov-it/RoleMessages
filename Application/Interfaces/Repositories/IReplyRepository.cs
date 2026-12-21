using Application.Common;
using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IReplyRepository
{
    Task AddAsync(MessageReply reply, CancellationToken ct);
    Task<MessageReply?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<(List<MessageReply> Items, int Total)> GetByMessageAsync(Guid messageId, PageQuery query, CancellationToken ct);
    void Remove(MessageReply reply);
    Task SaveChangesAsync(CancellationToken ct);
}
