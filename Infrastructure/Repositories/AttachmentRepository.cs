using Application.Common;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class AttachmentRepository(ApplicationDbContext db) : IAttachmentRepository
{
    public async Task AddAsync(Attachment attachment, CancellationToken ct) => await db.Attachments.AddAsync(attachment, ct);
    
    public Task<Attachment?> GetByIdAsync(Guid id, CancellationToken ct) => db.Attachments.FirstOrDefaultAsync(a => a.Id == id, ct);
    
    public void Remove(Attachment attachment) => db.Attachments.Remove(attachment);
    
    public Task SaveChangesAsync(CancellationToken ct) => db.SaveChangesAsync(ct);
}
