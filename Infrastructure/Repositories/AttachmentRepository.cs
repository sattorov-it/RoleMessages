using Application.Common;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class AttachmentRepository(ApplicationDbContext context) : IAttachmentRepository
{
    private readonly ApplicationDbContext _context = context;

    public async Task AddAsync(Attachment attachment, CancellationToken ct)
    {
        await _context.Attachments.AddAsync(attachment, ct);
    }

    public async Task<Attachment?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        return await _context.Attachments.FirstOrDefaultAsync(a => a.Id == id, ct);
    }

    public void Remove(Attachment attachment)
    {
        _context.Attachments.Remove(attachment);
    }

    public async Task SaveChangesAsync(CancellationToken ct)
    {
        await _context.SaveChangesAsync(ct);
    }
}
