using Application.Common;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

public class NotificationsController(INotificationService notifications) : ApiControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] PageQuery query, CancellationToken ct) => Result(await notifications.GetNotificationsAsync(UserId, query, ct));
    
    [HttpPut("{id:guid}/read")]
    public async Task<IActionResult> MarkAsRead(Guid id, CancellationToken ct) => Result(await notifications.MarkNotificationAsReadAsync(UserId, id, ct));
    
    [HttpPut("read-all")]
    public async Task<IActionResult> MarkAllAsRead(CancellationToken ct) => Result(await notifications.MarkAllAsReadAsync(UserId, ct));
}
