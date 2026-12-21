using Application.Common;
using Application.DTOs;
using Application.Interfaces.Services;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

/// <summary>Пользователи и свой профиль.</summary>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/users")]
[ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
public class UsersController(IUserService usersService) : BaseApiController
{
    private readonly IUserService users = usersService;

    /// <summary>Список активных пользователей.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<UserDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetUsers([FromQuery] PageQuery query, CancellationToken ct) => ToResult(await users.GetUsersAsync(query, true, ct));

    /// <summary>Пользователь по идентификатору.</summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(string id, CancellationToken ct) => ToResult(await users.GetUserByIdAsync(id, ct));

    /// <summary>Изменить свой профиль.</summary>
    [HttpPut("profile")]
    [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto request, CancellationToken ct) => ToResult(await users.UpdateProfileAsync(UserId, request, ct));
}
