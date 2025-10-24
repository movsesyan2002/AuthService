using AuthServiceInfrastucture.DbConnection;
using CoreLayer.Interfaces.RepositoryInterfaces;
using CoreLayer.Models;
using Microsoft.EntityFrameworkCore;

namespace AuthServiceInfrastucture.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AuthDbContext _context;

    public UserRepository(AuthDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<UserModel>> GetAllUsersAsync()
    {
        return await _context.Users.ToListAsync();
    }

    public async Task<UserModel> GetUserByIdAsync(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null)
            throw new KeyNotFoundException($"User with ID {id} not found.");

        return user;
    }
    
    public async Task<UserModel?> GetByUserNameOrEmailAsync(string? userNameOrEmail)
        => await _context.Users
            .Include(u => u.RefreshTokens)
            .FirstOrDefaultAsync(u => u.UserName == userNameOrEmail || u.Email == userNameOrEmail);

    public async Task AddAsync(UserModel userModel)
    {
        await _context.Users.AddAsync(userModel);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(UserModel userModel)
    {
        _context.Users.Update(userModel);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null)
            throw new KeyNotFoundException($"User with ID {id} not found.");

        _context.Users.Remove(user);
        await _context.SaveChangesAsync();
    }
}
