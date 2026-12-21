using Application.Common;
using Application.DTOs.Users;
using Domain.Enums;

namespace Application.Interfaces.Services;

public interface IUserService
{
    Task<ApiResponse<PagedResult<UserDto>>> GetUsersAsync(PageQuery query, bool onlyActive, CancellationToken ct);
    Task<ApiResponse<UserDto>> GetUserByIdAsync(string id, CancellationToken ct);
    Task<ApiResponse<UserDto>> UpdateProfileAsync(string userId, UpdateProfileDto dto, CancellationToken ct);
    Task<ApiResponse<UserDto>> BlockUserAsync(string adminId, string id, CancellationToken ct);
    Task<ApiResponse<UserDto>> UnblockUserAsync(string adminId, string id, CancellationToken ct);
    Task<ApiResponse<UserDto>> ChangeUserRoleAsync(string adminId, string id, UserRole role, CancellationToken ct);
}
