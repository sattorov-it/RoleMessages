using Application.Common;
using Application.DTOs.Messages;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;

namespace Tests;

// Простые подделки вместо базы данных
public class FakeMessages : IMessageRepository
{
    public List<Message> Items = new();
    public Task AddAsync(Message message, CancellationToken ct) { Items.Add(message); return Task.CompletedTask; }
    public Task<Message?> GetByIdAsync(Guid id, CancellationToken ct) => Task.FromResult(Items.FirstOrDefault(m => m.Id == id && !m.IsDeleted));
    public Task<(List<Message> Items, int Total)> GetFeedAsync(PageQuery query, CancellationToken ct) => All();
    public Task<(List<Message> Items, int Total)> GetMyAsync(string userId, PageQuery query, CancellationToken ct) => All();
    public Task<(List<Message> Items, int Total)> GetInboxAsync(string userId, PageQuery query, CancellationToken ct) => All();
    public Task<(List<Message> Items, int Total)> GetSentAsync(string userId, PageQuery query, CancellationToken ct) => All();
    public Task AddRecipientAsync(MessageRecipient recipient, CancellationToken ct) => Task.CompletedTask;
    public Task SaveChangesAsync(CancellationToken ct) => Task.CompletedTask;
    private Task<(List<Message> Items, int Total)> All() => Task.FromResult((Items, Items.Count));
}

public class FakeUsers : IUserRepository
{
    public Task<(List<AppUser> Items, int Total)> GetPageAsync(PageQuery query, bool onlyActive, CancellationToken ct) => Task.FromResult((new List<AppUser>(), 0));
    public Task<AppUser?> GetByIdAsync(string id, CancellationToken ct) => Task.FromResult<AppUser?>(null);
    public Task<List<string>> GetActiveIdsAsync(List<string> ids, CancellationToken ct) => Task.FromResult(ids);
    public Task<List<string>> GetAllActiveIdsAsync(CancellationToken ct) => Task.FromResult(new List<string> { "sender", "recipient", "stranger" });
    public Task ResetTokensAsync(AppUser user, CancellationToken ct) => Task.CompletedTask;
    public Task SaveChangesAsync(CancellationToken ct) => Task.CompletedTask;
}

public class FakeNotifications : INotificationRepository
{
    public List<Notification> Items = new();
    public Task AddRangeAsync(List<Notification> notifications, CancellationToken ct) { Items.AddRange(notifications); return Task.CompletedTask; }
    public Task<(List<Notification> Items, int Total)> GetByUserAsync(string userId, PageQuery query, CancellationToken ct) => Task.FromResult((Items, Items.Count));
    public Task<Notification?> GetByIdAsync(Guid id, CancellationToken ct) => Task.FromResult(Items.FirstOrDefault(n => n.Id == id));
    public Task MarkAllAsReadAsync(string userId, CancellationToken ct) => Task.CompletedTask;
    public Task SaveChangesAsync(CancellationToken ct) => Task.CompletedTask;
}

public class FakeAudit : IAuditLogRepository
{
    public void Add(string userId, string action, string entityName, string entityId, string details = "") { }
    public Task<(List<AuditLog> Items, int Total)> GetPageAsync(PageQuery query, CancellationToken ct) => Task.FromResult((new List<AuditLog>(), 0));
}

public class FakeNotifier : IRealtimeNotifier
{
    public List<string> MessageTargets = new();
    public Task ReceiveMessageAsync(List<string> userIds, MessageResponseDto message) { MessageTargets.AddRange(userIds); return Task.CompletedTask; }
    public Task ReceiveNotificationsAsync(List<Notification> notifications) => Task.CompletedTask;
    public Task MessageReadAsync(string senderId, Guid messageId, string readerId) => Task.CompletedTask;
}
