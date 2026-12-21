using Application.Common;
using Application.DTOs.Users;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController(IUserService users, IAdminService admin) : ApiControllerBase
{
    [HttpGet("users")]
    public async Task<IActionResult> GetUsers([FromQuery] PageQuery query, CancellationToken ct) => Result(await users.GetUsersAsync(query, false, ct));
    
    [HttpPut("users/{id}/role")]
    public async Task<IActionResult> ChangeRole(string id, ChangeRoleDto dto, CancellationToken ct) => Result(await users.ChangeUserRoleAsync(UserId, id, dto.Role, ct));
    
    [HttpPut("users/{id}/block")]
    public async Task<IActionResult> Block(string id, CancellationToken ct) => Result(await users.BlockUserAsync(UserId, id, ct));
    
    [HttpPut("users/{id}/unblock")]
    public async Task<IActionResult> Unblock(string id, CancellationToken ct) => Result(await users.UnblockUserAsync(UserId, id, ct));
    
    [HttpGet("statistics")]
    public async Task<IActionResult> Statistics(CancellationToken ct) => Result(await admin.GetStatisticsAsync(ct));
    
    [HttpGet("audit-logs")]
    public async Task<IActionResult> AuditLogs([FromQuery] PageQuery query, CancellationToken ct) => Result(await admin.GetAuditLogsAsync(query, ct));
}
