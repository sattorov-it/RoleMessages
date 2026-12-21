using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace WebApi.Hubs;

// Клиент только получает события. Отправка идёт через REST.
[Authorize]
public class MessageHub : Hub
{
}
