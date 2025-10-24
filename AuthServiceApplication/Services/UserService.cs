using CoreLayer.DTOs;
using CoreLayer.DTOs.AuthDto;
using CoreLayer.Interfaces.RepositoryInterfaces;
using CoreLayer.Interfaces.ServiceInterfaces;
using CoreLayer.Models;

namespace AuthServiceApplication.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepo;

    public UserService(IUserRepository userRepo)
    {
        _userRepo = userRepo;
    }
    

    public async Task<UserDto?> GetUserByIdAsync(int requesterId, int targetUserId)
    {
        var requester = await _userRepo.GetUserByIdAsync(requesterId);
     

        if (requester.Role != "Admin" && requesterId != targetUserId)
            return null;

        var targetUser = await _userRepo.GetUserByIdAsync(targetUserId);

        return new UserDto{Id = targetUser.Id,
            UserName = targetUser.UserName,
            Email = targetUser.Email,
            Role = targetUser.Role
            
        };
    }

    public async Task<IEnumerable<UserDto>> GetAllUsersAsync(int requesterId)
    {
        var requester = await _userRepo.GetUserByIdAsync(requesterId);
        if (requester.Role != "Admin")
            return Enumerable.Empty<UserDto>(); 

        var users = await _userRepo.GetAllUsersAsync();
        return users.Select(u => new UserDto
        {
            Id = u.Id,
            UserName = u.UserName,
            Email = u.Email,
            Role = u.Role
            
        });
    }
}
