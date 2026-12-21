using Application.Common;
using Application.DTOs.Auth;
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
    public async Task<ApiResponse<AuthResponseDto>> RegisterAsync(RegisterDto dto, CancellationToken ct)
    {
        var errors = AuthValidator.Validate(dto);
        if (errors.Count > 0)
            return ApiResponse<AuthResponseDto>.Fail(400, "Validation failed", errors);

        if (await userManager.FindByEmailAsync(dto.Email) != null || await userManager.FindByNameAsync(dto.UserName) != null)
            return ApiResponse<AuthResponseDto>.Fail(409, "Email or UserName is already taken");

        // Роль всегда Employee, другие роли назначает только Admin
        var user = new AppUser
        {
            FirstName = dto.FirstName.Trim(),
            LastName = dto.LastName.Trim(),
            Email = dto.Email,
            UserName = dto.UserName
        };

        var result = await userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
            return ApiResponse<AuthResponseDto>.Fail(400, "Validation failed", result.Errors.Select(e => e.Description).ToList());

        audit.Add(user.Id, "Register", "AppUser", user.Id);
        await users.SaveChangesAsync(ct);

        try
        {
            await email.SendAsync(user.Email!, "RoleMessages", $"Здравствуйте, {user.FirstName}! Регистрация прошла успешно.", ct);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Registration email was not sent");
        }

        return ApiResponse<AuthResponseDto>.Ok(tokens.Generate(user), "User registered", 201);
    }

    public async Task<ApiResponse<AuthResponseDto>> LoginAsync(LoginDto dto, CancellationToken ct)
    {
        var user = await userManager.FindByEmailAsync(dto.Email ?? "");
        if (user == null || await userManager.IsLockedOutAsync(user))
            return ApiResponse<AuthResponseDto>.Fail(401, "Invalid email or password");

        if (!await userManager.CheckPasswordAsync(user, dto.Password ?? ""))
        {
            await userManager.AccessFailedAsync(user); // защита от перебора пароля
            return ApiResponse<AuthResponseDto>.Fail(401, "Invalid email or password");
        }

        if (user.IsBlocked)
            return ApiResponse<AuthResponseDto>.Fail(403, "User is blocked");

        await userManager.ResetAccessFailedCountAsync(user);
        audit.Add(user.Id, "Login", "AppUser", user.Id);
        await users.SaveChangesAsync(ct);
        return ApiResponse<AuthResponseDto>.Ok(tokens.Generate(user), "Login successful");
    }

    public async Task<ApiResponse<object>> ChangePasswordAsync(string userId, ChangePasswordDto dto, CancellationToken ct)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user == null)
            return ApiResponse<object>.Fail(404, "User not found");

        var result = await userManager.ChangePasswordAsync(user, dto.CurrentPassword ?? "", dto.NewPassword ?? "");
        if (!result.Succeeded)
            return ApiResponse<object>.Fail(400, "Password was not changed", result.Errors.Select(e => e.Description).ToList());

        audit.Add(userId, "ChangePassword", "AppUser", userId);
        await users.SaveChangesAsync(ct);
        return ApiResponse<object>.Ok(null, "Password changed. Log in again");
    }
}
