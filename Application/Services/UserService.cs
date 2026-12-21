using System.Net;
using Application.Common;
using Application.DTOs;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Mappers;
using Application.Validators;
using Domain.Enums;

namespace Application.Services;

public class UserService(IUserRepository users, IAuditLogRepository audit) : IUserService
{
    private readonly IUserRepository _users = users;
    private readonly IAuditLogRepository _audit = audit;

    public async Task<ApiResponse<PagedResult<UserDto>>> GetUsersAsync(PageQuery query, bool onlyActive, CancellationToken ct)
    {
        var (items, total) = await _users.GetPageAsync(query, onlyActive, ct);
        return new ApiResponse<PagedResult<UserDto>>(HttpStatusCode.OK, "Success", query.ToResult(items.Select(UserMapper.ToDto).ToList(), total));
    }

    public async Task<ApiResponse<UserDto>> GetUserByIdAsync(string id, CancellationToken ct)
    {
        var user = await _users.GetByIdAsync(id, ct);
        return user == null
            ? new ApiResponse<UserDto>(HttpStatusCode.NotFound, "User not found")
            : new ApiResponse<UserDto>(HttpStatusCode.OK, "Success", UserMapper.ToDto(user));
    }

    public async Task<ApiResponse<UserDto>> UpdateProfileAsync(string userId, UpdateProfileDto dto, CancellationToken ct)
    {
        var errors = UserValidator.Validate(dto);
        if (errors.Count > 0)
            return new ApiResponse<UserDto>(HttpStatusCode.BadRequest, "Validation failed") { Errors = errors };

        var user = await _users.GetByIdAsync(userId, ct);
        if (user == null)
            return new ApiResponse<UserDto>(HttpStatusCode.NotFound, "User not found");

        user.FirstName = dto.FirstName.Trim();
        user.LastName = dto.LastName.Trim();
        await _users.SaveChangesAsync(ct);
        return new ApiResponse<UserDto>(HttpStatusCode.OK, "Profile updated", UserMapper.ToDto(user));
    }

    public Task<ApiResponse<UserDto>> BlockUserAsync(string adminId, string id, CancellationToken ct)
    {
        return SetBlockedAsync(adminId, id, true, ct);
    }

    public Task<ApiResponse<UserDto>> UnblockUserAsync(string adminId, string id, CancellationToken ct)
    {
        return SetBlockedAsync(adminId, id, false, ct);
    }

    private async Task<ApiResponse<UserDto>> SetBlockedAsync(string adminId, string id, bool isBlocked, CancellationToken ct)
    {
        if (adminId == id)
            return new ApiResponse<UserDto>(HttpStatusCode.Conflict, "You cannot block yourself");

        var user = await _users.GetByIdAsync(id, ct);
        if (user == null)
            return new ApiResponse<UserDto>(HttpStatusCode.NotFound, "User not found");

        user.IsBlocked = isBlocked;
        _audit.Add(adminId, isBlocked ? "BlockUser" : "UnblockUser", "AppUser", id);
        await _users.ResetTokensAsync(user, ct);
        return new ApiResponse<UserDto>(HttpStatusCode.OK, isBlocked ? "User blocked" : "User unblocked", UserMapper.ToDto(user));
    }

    public async Task<ApiResponse<UserDto>> ChangeUserRoleAsync(string adminId, string id, UserRole role, CancellationToken ct)
    {
        if (!Enum.IsDefined(role))
            return new ApiResponse<UserDto>(HttpStatusCode.BadRequest, "Role is invalid");
        if (adminId == id)
            return new ApiResponse<UserDto>(HttpStatusCode.Conflict, "You cannot change your own role");

        var user = await _users.GetByIdAsync(id, ct);
        if (user == null)
            return new ApiResponse<UserDto>(HttpStatusCode.NotFound, "User not found");

        _audit.Add(adminId, "ChangeRole", "AppUser", id, $"{user.Role} -> {role}");
        user.Role = role;
        await _users.ResetTokensAsync(user, ct);
        return new ApiResponse<UserDto>(HttpStatusCode.OK, "Role changed", UserMapper.ToDto(user));
    }
}
