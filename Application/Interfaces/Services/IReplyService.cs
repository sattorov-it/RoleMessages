using Application.Common;
using Application.DTOs.Replies;

namespace Application.Interfaces.Services;

public interface IReplyService
{
    Task<ApiResponse<ReplyDto>> AddReplyAsync(string userId, Guid messageId, CreateReplyDto dto, CancellationToken ct);
    Task<ApiResponse<PagedResult<ReplyDto>>> GetRepliesAsync(string userId, Guid messageId, PageQuery query, CancellationToken ct);
    Task<ApiResponse<object>> DeleteReplyAsync(string userId, Guid id, CancellationToken ct);
}
