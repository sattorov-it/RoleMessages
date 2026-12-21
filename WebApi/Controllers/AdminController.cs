using Application.Common;
using Application.DTOs;
using Application.Interfaces.Services;
using Asp.Versioning;
using Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

/// <summary>Управление системой. Только Admin.</summary>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/admin")]
[ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
[Authorize(Roles = Roles.AdminOnly)]
public class AdminController(IUserService usersService, IAdminService adminService) : BaseApiController
{
    private readonly IUserService users = usersService;
    private readonly IAdminService admin = adminService;

    /// <summary>Все пользователи, включая заблокированных.</summary>
    [HttpGet("users")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<UserDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetUsers([FromQuery] PageQuery query, CancellationToken ct) => ToResult(await users.GetUsersAsync(query, false, ct));

    /// <summary>Изменить роль пользователя.</summary>
    [HttpPut("users/{id}/role")]
    [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ChangeRole(string id, [FromBody] ChangeRoleDto request, CancellationToken ct) => ToResult(await users.ChangeUserRoleAsync(UserId, id, request.Role, ct));

    /// <summary>Заблокировать пользователя.</summary>
    [HttpPut("users/{id}/block")]
    [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Block(string id, CancellationToken ct) => ToResult(await users.BlockUserAsync(UserId, id, ct));

    /// <summary>Разблокировать пользователя.</summary>
    [HttpPut("users/{id}/unblock")]
    [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Unblock(string id, CancellationToken ct) => ToResult(await users.UnblockUserAsync(UserId, id, ct));

    /// <summary>Статистика системы.</summary>
    [HttpGet("statistics")]
    [ProducesResponseType(typeof(ApiResponse<StatisticsDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Statistics(CancellationToken ct) => ToResult(await admin.GetStatisticsAsync(ct));

    /// <summary>Журнал действий.</summary>
    [HttpGet("audit-logs")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<AuditLogDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> AuditLogs([FromQuery] PageQuery query, CancellationToken ct) => ToResult(await admin.GetAuditLogsAsync(query, ct));
}
