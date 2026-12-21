using Application.Common;
using Application.DTOs;
using Application.Interfaces.Services;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

/// <summary>Сообщения и объявления.</summary>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/messages")]
[ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
public class MessagesController(IMessageService messagesService) : BaseApiController
{
    private readonly IMessageService messages = messagesService;

    /// <summary>Отправить сообщение или объявление.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<MessageResponseDto>), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] CreateMessageDto request, CancellationToken ct) => ToResult(await messages.CreateMessageAsync(UserId, request, ct));

    /// <summary>Общая лента. Чужие личные и групповые сообщения скрыты.</summary>
    [HttpGet("feed")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<FeedItemDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Feed([FromQuery] PageQuery query, CancellationToken ct) => ToResult(await messages.GetFeedAsync(UserId, query, ct));

    /// <summary>Все свои сообщения: отправленные и полученные.</summary>
    [HttpGet("my")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<MessageListDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> My([FromQuery] PageQuery query, CancellationToken ct) => ToResult(await messages.GetMyMessagesAsync(UserId, query, ct));

    /// <summary>Входящие сообщения.</summary>
    [HttpGet("inbox")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<MessageListDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Inbox([FromQuery] PageQuery query, CancellationToken ct) => ToResult(await messages.GetInboxAsync(UserId, query, ct));

    /// <summary>Отправленные сообщения.</summary>
    [HttpGet("sent")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<MessageListDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Sent([FromQuery] PageQuery query, CancellationToken ct) => ToResult(await messages.GetSentMessagesAsync(UserId, query, ct));

    /// <summary>Сообщение по идентификатору. 403, если нет доступа.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<MessageResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct) => ToResult(await messages.GetMessageByIdAsync(UserId, id, ct));

    /// <summary>Отметить как прочитанное.</summary>
    [HttpPut("{id:guid}/read")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> MarkAsRead(Guid id, CancellationToken ct) => ToResult(await messages.MarkAsReadAsync(UserId, id, ct));

    /// <summary>Удалить своё сообщение.</summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct) => ToResult(await messages.DeleteMessageAsync(UserId, id, ct));
}
