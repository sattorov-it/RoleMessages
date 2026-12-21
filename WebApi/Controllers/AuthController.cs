using Application.Common;
using Application.DTOs;
using Application.Interfaces.Services;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

/// <summary>Регистрация, вход и смена пароля.</summary>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/auth")]
[ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
public class AuthController(IAuthService authService) : BaseApiController
{
    private readonly IAuthService auth = authService;

    /// <summary>Регистрация. Новый пользователь получает роль Employee.</summary>
    [AllowAnonymous]
    [HttpPost("register")]
    [ProducesResponseType(typeof(ApiResponse<AuthResponseDto>), StatusCodes.Status201Created)]
    public async Task<IActionResult> Register([FromBody] RegisterDto request, CancellationToken ct) => ToResult(await auth.RegisterAsync(request, ct));

    /// <summary>Вход по номеру телефона и паролю.</summary>
    [AllowAnonymous]
    [HttpPost("login")]
    [ProducesResponseType(typeof(ApiResponse<AuthResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Login([FromBody] LoginDto request, CancellationToken ct) => ToResult(await auth.LoginAsync(request, ct));

    /// <summary>Смена пароля. После неё нужно войти заново.</summary>
    [HttpPost("change-password")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto request, CancellationToken ct) => ToResult(await auth.ChangePasswordAsync(UserId, request, ct));
}
