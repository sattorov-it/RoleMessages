using Application.Common;
using Application.DTOs;
using Application.Interfaces.Services;
using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

/// <summary>Вложения сообщений и ответов.</summary>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/attachments")]
[ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
public class AttachmentsController(IAttachmentService attachmentsService) : BaseApiController
{
    private readonly IAttachmentService attachments = attachmentsService;

    /// <summary>Загрузить файл к своему сообщению или ответу.</summary>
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
        return ToResult(await attachments.UploadAsync(UserId, dto, ct));
    }
    
    /// <summary>Скачать файл. Успешный ответ это сам файл, а не ApiResponse.</summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Download(Guid id, CancellationToken ct)
    {
        var result = await attachments.DownloadAsync(UserId, id, ct);
        if (!result.Success)
            return ToResult(result);
    
        return File(result.Data!.Content, result.Data.ContentType, result.Data.FileName);
    }
    
    /// <summary>Удалить свой файл.</summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct) => ToResult(await attachments.DeleteAsync(UserId, id, ct));
}
