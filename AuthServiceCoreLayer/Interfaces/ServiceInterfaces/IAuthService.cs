using CoreLayer.DTOs;
using CoreLayer.DTOs.AuthDto;

namespace CoreLayer.Interfaces.ServiceInterfaces;

public interface IAuthService
{
    Task<AuthResponseDto?> RegisterAsync(RegisterDto dto); 
    Task<AuthResponseDto?> LoginAsync(LoginDto dto); 
    Task<AuthResponseDto?> RefreshAsync(RefreshRequestDto dto); 
    Task<bool> RevokeRefreshTokenAsync(string? refreshToken);
}