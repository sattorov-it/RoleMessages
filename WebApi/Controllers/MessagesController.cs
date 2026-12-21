using Application.Common;
using Application.DTOs.Messages;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

public class MessagesController(IMessageService messages) : ApiControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(CreateMessageDto dto, CancellationToken ct) => Result(await messages.CreateMessageAsync(UserId, dto, ct));
    
    [HttpGet("feed")]
    public async Task<IActionResult> Feed([FromQuery] PageQuery query, CancellationToken ct) => Result(await messages.GetFeedAsync(UserId, query, ct));
    
    [HttpGet("my")]
    public async Task<IActionResult> My([FromQuery] PageQuery query, CancellationToken ct) => Result(await messages.GetMyMessagesAsync(UserId, query, ct));
    
    [HttpGet("inbox")]
    public async Task<IActionResult> Inbox([FromQuery] PageQuery query, CancellationToken ct) => Result(await messages.GetInboxAsync(UserId, query, ct));
    
    [HttpGet("sent")]
    public async Task<IActionResult> Sent([FromQuery] PageQuery query, CancellationToken ct) => Result(await messages.GetSentMessagesAsync(UserId, query, ct));
    
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct) => Result(await messages.GetMessageByIdAsync(UserId, id, ct));
    
    [HttpPut("{id:guid}/read")]
    public async Task<IActionResult> MarkAsRead(Guid id, CancellationToken ct) => Result(await messages.MarkAsReadAsync(UserId, id, ct));
    
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct) => Result(await messages.DeleteMessageAsync(UserId, id, ct));
}
