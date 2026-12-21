using Application.Common;
using Application.DTOs;
using Application.Interfaces.Services;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

/// <summary>Свои уведомления.</summary>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/notifications")]
[ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
public class NotificationsController(INotificationService notificationsService) : BaseApiController
{
    private readonly INotificationService notifications = notificationsService;

    /// <summary>Список уведомлений.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<NotificationDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Get([FromQuery] PageQuery query, CancellationToken ct) => ToResult(await notifications.GetNotificationsAsync(UserId, query, ct));

    /// <summary>Отметить уведомление прочитанным.</summary>
    [HttpPut("{id:guid}/read")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> MarkAsRead(Guid id, CancellationToken ct) => ToResult(await notifications.MarkNotificationAsReadAsync(UserId, id, ct));

    /// <summary>Отметить все прочитанными.</summary>
    [HttpPut("read-all")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    public async Task<IActionResult> MarkAllAsRead(CancellationToken ct) => ToResult(await notifications.MarkAllAsReadAsync(UserId, ct));
}
