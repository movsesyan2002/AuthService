using System.Security.Cryptography;
using System.Text;
using CoreLayer.DTOs;
using CoreLayer.DTOs.AuthDto;
using CoreLayer.Interfaces.RepositoryInterfaces;
using CoreLayer.Interfaces.ServiceInterfaces;
using CoreLayer.Models;
using Microsoft.Extensions.Logging;

namespace AuthServiceApplication.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IJwtService _jwtService;
    private readonly ILogger<AuthService> _logger;

    public AuthService(IUserRepository userRepository, IRefreshTokenRepository repository, IJwtService service,
        ILogger<AuthService> logger)
    {
        _userRepository = userRepository;
        _refreshTokenRepository = repository;
        _jwtService = service;
        _logger = logger;
    }
    
    public async Task<AuthResponseDto?> RegisterAsync(RegisterDto dto)
    {
        var existing = await _userRepository.GetByUserNameOrEmailAsync(dto.Email);
        if (existing != null)
            throw new UnauthorizedAccessException("The user is exist");

        string role;
        CreatePasswordHash(dto.Password, out var hash, out var salt);

        if (dto.Email == "davmovsesyan44@gmail.com")
            role = "Admin";
        else
            role = "User";
        
        
        var user = new UserModel()
        {
            UserName = dto.UserName,
            Email = dto.Email,
            PasswordHash = hash,
            PasswordSalt = salt,
            Role = role,
            RefreshTokens = new List<RefreshToken>()
        };

        await _userRepository.AddAsync(user);
        _logger.LogInformation($"New user registered {user.UserName}");

        return await GenerateAuthResponseAsync(user);
    }

    public async Task<AuthResponseDto?> LoginAsync(LoginDto dto)
    {
        var user = await _userRepository.GetByUserNameOrEmailAsync(dto.UserNameOrEmail);
        if (user == null)
        {
            _logger.LogInformation("User not found");
            throw new UnauthorizedAccessException("User not found");
        }

        if (!VerifyPassword(dto.Password, user.PasswordHash, user.PasswordSalt))
        {
            _logger.LogInformation("Invalid password");
            throw new UnauthorizedAccessException("Password is invalid");
        }
        
        _logger.LogInformation($"User logged in {user.UserName}");

        return await GenerateAuthResponseAsync(user);
    }

    public async Task<AuthResponseDto?> RefreshAsync(RefreshRequestDto dto)
    {
        var refreshtoken = await _refreshTokenRepository.GetByTokenAsync(dto.RefreshToken);
        if (refreshtoken == null || !refreshtoken.IsActive)
        {
            _logger.LogWarning("Invalid refresh token");
            return null;
        }
        
        refreshtoken.IsRevoked = true;

        var newRt = _jwtService.CreateRefreshToken();
        refreshtoken.User!.RefreshTokens!.Add(newRt);
        await _refreshTokenRepository.UpdateAsync(refreshtoken);

        var accessToken = _jwtService.CreateJwtToken(refreshtoken.User);
        return new AuthResponseDto{
            AccessToken = accessToken,
            RefreshToken = newRt.Token,
            Role = refreshtoken.User.Role,
            UserName = refreshtoken.User.UserName
        };
    }

    public async Task<bool> RevokeRefreshTokenAsync(string? refreshToken)
    {
        var rt = await _refreshTokenRepository.GetByTokenAsync(refreshToken);
        if (rt == null || !rt.IsActive) return false;

        rt.IsRevoked = true;
        await _refreshTokenRepository.UpdateAsync(rt);
        _logger.LogInformation("Refresh token revoked");
        return true;
    }
    
    private async Task<AuthResponseDto> GenerateAuthResponseAsync(UserModel user)
    {
        var refreshToken = _jwtService.CreateRefreshToken();
        user.RefreshTokens!.Add(refreshToken);
        await _refreshTokenRepository.AddAsync(refreshToken);

        var accessToken = _jwtService.CreateJwtToken(user);

        return new AuthResponseDto{AccessToken = accessToken,RefreshToken = refreshToken.Token,Role = user.Role,UserName = user.UserName};
    }

    private void CreatePasswordHash(string? password, out byte[] hash, out byte[] salt)
    {
        using var hmac = new HMACSHA512();
        salt = hmac.Key;
        hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
    }

    private bool VerifyPassword(string? password, byte[]? storedHash, byte[]? storedSalt)
    {
        using var hmac = new HMACSHA512(storedSalt);
        var computed = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
        return computed.SequenceEqual(storedHash);
    }
}