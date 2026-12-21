using Application.Common;
using Application.DTOs.Auth;

namespace Application.Interfaces.Services;

public interface IAuthService
{
    Task<ApiResponse<AuthResponseDto>> RegisterAsync(RegisterDto dto, CancellationToken ct);
    Task<ApiResponse<AuthResponseDto>> LoginAsync(LoginDto dto, CancellationToken ct);
    Task<ApiResponse<object>> ChangePasswordAsync(string userId, ChangePasswordDto dto, CancellationToken ct);
}
