using System.Security.Claims;
using CoreLayer.Interfaces.ServiceInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthServiceWeb.Api.Controllers;

[ApiController]
[Route("api/[controller]")]

public class UserController : ControllerBase
{
    private readonly IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService = userService;
    }
    
    
    [HttpGet("{id}")]
    [Authorize] 
    public async Task<IActionResult> GetUserById(int id)
    {
        var requesterId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
        var user = await _userService.GetUserByIdAsync(requesterId, id);

        if (user == null)
            return Forbid("You do not have permission to view this user");

        return Ok(user);
    }

 
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAllUsers()
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (claim == null)
            throw new UnauthorizedAccessException("User ID claim is missing in the token.");

        int requesterId = int.Parse(claim.Value);
        var users = await _userService.GetAllUsersAsync(requesterId);

        return Ok(users);
    }
}