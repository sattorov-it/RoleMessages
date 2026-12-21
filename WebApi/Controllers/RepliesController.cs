using Application.Common;
using Application.DTOs.Replies;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

public class RepliesController(IReplyService replies) : ApiControllerBase
{
    [HttpPost("~/api/v{version:apiVersion}/messages/{messageId:guid}/replies")]
    public async Task<IActionResult> Add(Guid messageId, CreateReplyDto dto, CancellationToken ct) => Result(await replies.AddReplyAsync(UserId, messageId, dto, ct));
    
    [HttpGet("~/api/v{version:apiVersion}/messages/{messageId:guid}/replies")]
    public async Task<IActionResult> Get(Guid messageId, [FromQuery] PageQuery query, CancellationToken ct) => Result(await replies.GetRepliesAsync(UserId, messageId, query, ct));
    
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct) => Result(await replies.DeleteReplyAsync(UserId, id, ct));
}
