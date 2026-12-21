using Domain.Entities;
using Domain.Enums;

namespace Application.Services;

public static class AccessRules
{
    // Единое правило доступа. Роль (даже Admin) здесь не учитывается.
    public static bool CanRead(Message message, string userId)
    {
        return message.MessageType == MessageType.Announcement
            || message.SenderId == userId
            || message.Recipients.Any(r => r.RecipientId == userId);
    }
}
