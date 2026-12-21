using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class MessageRecipientConfiguration : IEntityTypeConfiguration<MessageRecipient>
{
    public void Configure(EntityTypeBuilder<MessageRecipient> builder)
    {
        builder.Property(r => r.Id).ValueGeneratedNever();
        builder.HasOne(r => r.Message).WithMany(m => m.Recipients).HasForeignKey(r => r.MessageId);
        builder.HasOne(r => r.Recipient).WithMany().HasForeignKey(r => r.RecipientId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(r => r.RecipientId);
        builder.HasIndex(r => new { r.MessageId, r.RecipientId }).IsUnique();
        builder.HasQueryFilter(r => !r.Message!.IsDeleted);
    }
}
