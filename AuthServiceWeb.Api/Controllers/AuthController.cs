using CoreLayer.DTOs;
using CoreLayer.DTOs.AuthDto;
using CoreLayer.Interfaces.ServiceInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthServiceWeb.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _auth;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IAuthService service, ILogger<AuthController> logger)
    {
        _auth = service;
        _logger = logger;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromForm] RegisterDto dto)
    {
        var result = await _auth.RegisterAsync(dto);

        return Ok();
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromForm] LoginDto dto)
    {
        var result = await _auth.LoginAsync(dto);

        return Ok(result);
    }
    
    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh([FromForm] RefreshRequestDto dto)
    {
        var result = await _auth.RefreshAsync(dto);
        if (result == null)
            return Unauthorized(new { message = "Invalid or expired refresh token" });

        return Ok(result);
    }
    
    [HttpPost("revoke")]
    [Authorize] 
    public async Task<IActionResult> Revoke([FromForm] RefreshRequestDto dto)
    {
        var success = await _auth.RevokeRefreshTokenAsync(dto.RefreshToken);
        if (!success)
            return BadRequest(new { message = "Token not found or already revoked" });

        return Ok(new { message = "Refresh token revoked" });
    }
}