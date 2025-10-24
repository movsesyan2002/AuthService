using CoreLayer.Models;

namespace CoreLayer.Interfaces.RepositoryInterfaces;

public interface IUserRepository
{
    Task<IEnumerable<UserModel>> GetAllUsersAsync();
    Task<UserModel> GetUserByIdAsync(int id);
    
    Task<UserModel?> GetByUserNameOrEmailAsync(string? userNameOrEmail);
    Task AddAsync(UserModel userModel);
    Task UpdateAsync(UserModel userModel);
    Task DeleteAsync(int id);
}