using CoreLayer.DTOs;
using CoreLayer.DTOs.AuthDto;

namespace CoreLayer.Interfaces.ServiceInterfaces;

public interface IUserService
{
    Task<IEnumerable<UserDto>> GetAllUsersAsync(int requesterId);
    Task<UserDto?> GetUserByIdAsync(int requesterId, int userId);
}