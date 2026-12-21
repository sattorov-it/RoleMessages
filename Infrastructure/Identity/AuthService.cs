using System.Net;
using Application.Common;
using Application.DTOs;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Validators;
using Domain.Entities;
using Infrastructure.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Identity;

public class AuthService(
    UserManager<AppUser> userManager,
    JwtTokenGenerator tokens,
    IAuditLogRepository audit,
    IUserRepository users,
    IEmailService email,
    ILogger<AuthService> logger) : IAuthService
{
    private readonly UserManager<AppUser> _userManager = userManager;
    private readonly JwtTokenGenerator _tokens = tokens;
    private readonly IAuditLogRepository _audit = audit;
    private readonly IUserRepository _users = users;
    private readonly IEmailService _email = email;
    private readonly ILogger<AuthService> _logger = logger;

    public async Task<ApiResponse<AuthResponseDto>> RegisterAsync(RegisterDto dto, CancellationToken ct)
    {
        var errors = AuthValidator.Validate(dto);
        if (errors.Count > 0)
            return new ApiResponse<AuthResponseDto>(HttpStatusCode.BadRequest, "Validation failed") { Errors = errors };

        var phone = PhoneHelper.OnlyDigits(dto.Phone);
        if (await _userManager.FindByNameAsync(phone) != null)
            return new ApiResponse<AuthResponseDto>(HttpStatusCode.Conflict, "This phone number is already registered");

        // пустой email храним как null, иначе сработает уникальный индекс
        var emailAddress = string.IsNullOrWhiteSpace(dto.Email) ? null : dto.Email.Trim();
        if (emailAddress != null && await _userManager.FindByEmailAsync(emailAddress) != null)
            return new ApiResponse<AuthResponseDto>(HttpStatusCode.Conflict, "Email is already taken");

        // Роль всегда Employee, другие роли назначает только Admin
        var user = new AppUser
        {
            FirstName = dto.FirstName.Trim(),
            LastName = dto.LastName.Trim(),
            Email = emailAddress,
            UserName = phone, // вход по номеру телефона
            PhoneNumber = phone
        };

        var result = await _userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
            return new ApiResponse<AuthResponseDto>(HttpStatusCode.BadRequest, "Validation failed") { Errors = result.Errors.Select(e => e.Description).ToList() };

        _audit.Add(user.Id, "Register", "AppUser", user.Id);
        await _users.SaveChangesAsync(ct);

        if (user.Email != null)
        {
            try
            {
                await _email.SendAsync(user.Email!, "RoleMessages", $"Здравствуйте, {user.FirstName}! Регистрация прошла успешно.", ct);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Registration email was not sent");
            }
        }

        return new ApiResponse<AuthResponseDto>(HttpStatusCode.Created, "User registered", _tokens.Generate(user));
    }

    public async Task<ApiResponse<AuthResponseDto>> LoginAsync(LoginDto dto, CancellationToken ct)
    {
        var user = await _userManager.FindByNameAsync(PhoneHelper.OnlyDigits(dto.Phone));
        if (user == null || await _userManager.IsLockedOutAsync(user))
            return new ApiResponse<AuthResponseDto>(HttpStatusCode.Unauthorized, "Invalid phone or password");

        if (!await _userManager.CheckPasswordAsync(user, dto.Password ?? ""))
        {
            await _userManager.AccessFailedAsync(user); // защита от перебора пароля
            return new ApiResponse<AuthResponseDto>(HttpStatusCode.Unauthorized, "Invalid phone or password");
        }

        if (user.IsBlocked)
            return new ApiResponse<AuthResponseDto>(HttpStatusCode.Forbidden, "User is blocked");

        await _userManager.ResetAccessFailedCountAsync(user);
        _audit.Add(user.Id, "Login", "AppUser", user.Id);
        await _users.SaveChangesAsync(ct);
        return new ApiResponse<AuthResponseDto>(HttpStatusCode.OK, "Login successful", _tokens.Generate(user));
    }

    public async Task<ApiResponse<object>> ChangePasswordAsync(string userId, ChangePasswordDto dto, CancellationToken ct)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
            return new ApiResponse<object>(HttpStatusCode.NotFound, "User not found");

        var result = await _userManager.ChangePasswordAsync(user, dto.CurrentPassword ?? "", dto.NewPassword ?? "");
        if (!result.Succeeded)
            return new ApiResponse<object>(HttpStatusCode.BadRequest, "Password was not changed") { Errors = result.Errors.Select(e => e.Description).ToList() };

        _audit.Add(userId, "ChangePassword", "AppUser", userId);
        await _users.SaveChangesAsync(ct);
        return new ApiResponse<object>(HttpStatusCode.OK, "Password changed. Log in again");
    }
}
