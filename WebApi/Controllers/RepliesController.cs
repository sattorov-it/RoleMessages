using Application.Common;
using Application.DTOs;
using Application.Interfaces.Services;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

/// <summary>Ответы на сообщения.</summary>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/replies")]
[ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
public class RepliesController(IReplyService repliesService) : BaseApiController
{
    private readonly IReplyService replies = repliesService;

    /// <summary>Добавить ответ.</summary>
    [HttpPost("~/api/v{version:apiVersion}/messages/{messageId:guid}/replies")]
    [ProducesResponseType(typeof(ApiResponse<ReplyDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Add(Guid messageId, [FromBody] CreateReplyDto request, CancellationToken ct) => ToResult(await replies.AddReplyAsync(UserId, messageId, request, ct));

    /// <summary>Ответы на сообщение.</summary>
    [HttpGet("~/api/v{version:apiVersion}/messages/{messageId:guid}/replies")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<ReplyDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get(Guid messageId, [FromQuery] PageQuery query, CancellationToken ct) => ToResult(await replies.GetRepliesAsync(UserId, messageId, query, ct));

    /// <summary>Удалить свой ответ.</summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct) => ToResult(await replies.DeleteReplyAsync(UserId, id, ct));
}
