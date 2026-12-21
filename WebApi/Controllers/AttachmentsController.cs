using Application.DTOs.Attachments;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

public class AttachmentsController(IAttachmentService attachments) : ApiControllerBase
{
    [HttpPost]
    [RequestSizeLimit(11 * 1024 * 1024)]
    public async Task<IActionResult> Upload(IFormFile file, [FromForm] Guid? messageId, [FromForm] Guid? replyId, CancellationToken ct)
    {
        await using var stream = file.OpenReadStream();
        var dto = new UploadFileDto
        {
            MessageId = messageId,
            ReplyId = replyId,
            FileName = file.FileName,
            ContentType = file.ContentType,
            FileSize = file.Length,
            Content = stream
        };
        return Result(await attachments.UploadAsync(UserId, dto, ct));
    }
    
    // Успешный ответ здесь это сам файл, а не ApiResponse
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Download(Guid id, CancellationToken ct)
    {
        var result = await attachments.DownloadAsync(UserId, id, ct);
        if (!result.Success)
            return Result(result);
    
        return File(result.Data!.Content, result.Data.ContentType, result.Data.FileName);
    }
    
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct) => Result(await attachments.DeleteAsync(UserId, id, ct));
}
