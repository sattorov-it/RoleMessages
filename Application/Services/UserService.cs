using Application.Common;
using Application.DTOs.Users;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Validators;
using Domain.Enums;

namespace Application.Services;

public class UserService(IUserRepository users, IAuditLogRepository audit) : IUserService
{
    public async Task<ApiResponse<PagedResult<UserDto>>> GetUsersAsync(PageQuery query, bool onlyActive, CancellationToken ct)
    {
        var (items, total) = await users.GetPageAsync(query, onlyActive, ct);
        return ApiResponse<PagedResult<UserDto>>.Ok(query.ToResult(items.Select(Mapper.ToDto).ToList(), total));
    }

    public async Task<ApiResponse<UserDto>> GetUserByIdAsync(string id, CancellationToken ct)
    {
        var user = await users.GetByIdAsync(id, ct);
        return user == null
            ? ApiResponse<UserDto>.Fail(404, "User not found")
            : ApiResponse<UserDto>.Ok(Mapper.ToDto(user));
    }

    public async Task<ApiResponse<UserDto>> UpdateProfileAsync(string userId, UpdateProfileDto dto, CancellationToken ct)
    {
        var errors = UserValidator.Validate(dto);
        if (errors.Count > 0)
            return ApiResponse<UserDto>.Fail(400, "Validation failed", errors);

        var user = await users.GetByIdAsync(userId, ct);
        if (user == null)
            return ApiResponse<UserDto>.Fail(404, "User not found");

        user.FirstName = dto.FirstName.Trim();
        user.LastName = dto.LastName.Trim();
        await users.SaveChangesAsync(ct);
        return ApiResponse<UserDto>.Ok(Mapper.ToDto(user), "Profile updated");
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
            return ApiResponse<UserDto>.Fail(409, "You cannot block yourself");

        var user = await users.GetByIdAsync(id, ct);
        if (user == null)
            return ApiResponse<UserDto>.Fail(404, "User not found");

        user.IsBlocked = isBlocked;
        audit.Add(adminId, isBlocked ? "BlockUser" : "UnblockUser", "AppUser", id);
        await users.ResetTokensAsync(user, ct);
        return ApiResponse<UserDto>.Ok(Mapper.ToDto(user), isBlocked ? "User blocked" : "User unblocked");
    }

    public async Task<ApiResponse<UserDto>> ChangeUserRoleAsync(string adminId, string id, UserRole role, CancellationToken ct)
    {
        if (!Enum.IsDefined(role))
            return ApiResponse<UserDto>.Fail(400, "Role is invalid");
        if (adminId == id)
            return ApiResponse<UserDto>.Fail(409, "You cannot change your own role");

        var user = await users.GetByIdAsync(id, ct);
        if (user == null)
            return ApiResponse<UserDto>.Fail(404, "User not found");

        audit.Add(adminId, "ChangeRole", "AppUser", id, $"{user.Role} -> {role}");
        user.Role = role;
        await users.ResetTokensAsync(user, ct);
        return ApiResponse<UserDto>.Ok(Mapper.ToDto(user), "Role changed");
    }
}
