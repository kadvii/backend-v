using eVisaPlatform.Application.DTOs.Auth;
using eVisaPlatform.Application.Common;

namespace eVisaPlatform.Application.Interfaces;

public interface IAuthService
{
    Task<ApiResponse<LoginResponseDto>> LoginAsync(LoginDto dto);
    Task<ApiResponse<LoginResponseDto>> RefreshTokenAsync(RefreshTokenDto dto);
    Task<ApiResponse> LogoutAsync(LogoutDto dto);
    Task<ApiResponse<RegisterResponseDto>> RegisterAsync(RegisterDto dto);
}
