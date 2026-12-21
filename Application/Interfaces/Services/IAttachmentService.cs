using Application.Common;
using Application.DTOs.Attachments;

namespace Application.Interfaces.Services;

public interface IAttachmentService
{
    Task<ApiResponse<AttachmentDto>> UploadAsync(string userId, UploadFileDto dto, CancellationToken ct);
    Task<ApiResponse<DownloadFileDto>> DownloadAsync(string userId, Guid id, CancellationToken ct);
    Task<ApiResponse<object>> DeleteAsync(string userId, Guid id, CancellationToken ct);
}
