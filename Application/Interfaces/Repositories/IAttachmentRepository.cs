using Application.Common;
using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IAttachmentRepository
{
    Task AddAsync(Attachment attachment, CancellationToken ct);
    Task<Attachment?> GetByIdAsync(Guid id, CancellationToken ct);
    void Remove(Attachment attachment);
    Task SaveChangesAsync(CancellationToken ct);
}
