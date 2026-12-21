using Application.Common;
using Application.DTOs.Messages;

namespace Application.Interfaces.Services;

public interface IMessageService
{
    Task<ApiResponse<MessageResponseDto>> CreateMessageAsync(string userId, CreateMessageDto dto, CancellationToken ct);
    Task<ApiResponse<PagedResult<FeedItemDto>>> GetFeedAsync(string userId, PageQuery query, CancellationToken ct);
    Task<ApiResponse<MessageResponseDto>> GetMessageByIdAsync(string userId, Guid id, CancellationToken ct);
    Task<ApiResponse<PagedResult<MessageListDto>>> GetMyMessagesAsync(string userId, PageQuery query, CancellationToken ct);
    Task<ApiResponse<PagedResult<MessageListDto>>> GetInboxAsync(string userId, PageQuery query, CancellationToken ct);
    Task<ApiResponse<PagedResult<MessageListDto>>> GetSentMessagesAsync(string userId, PageQuery query, CancellationToken ct);
    Task<ApiResponse<object>> MarkAsReadAsync(string userId, Guid id, CancellationToken ct);
    Task<ApiResponse<object>> DeleteMessageAsync(string userId, Guid id, CancellationToken ct);
}
