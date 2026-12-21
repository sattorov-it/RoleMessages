using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class MessageReplyConfiguration : IEntityTypeConfiguration<MessageReply>
{
    public void Configure(EntityTypeBuilder<MessageReply> builder)
    {
        builder.Property(r => r.Id).ValueGeneratedNever();
        builder.Property(r => r.Content).HasMaxLength(5000);
        builder.HasOne(r => r.Message).WithMany(m => m.Replies).HasForeignKey(r => r.MessageId);
        builder.HasOne(r => r.Sender).WithMany().HasForeignKey(r => r.SenderId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(r => r.CreatedAt);
        builder.HasQueryFilter(r => !r.Message!.IsDeleted);
    }
}
