using AuthServiceInfrastucture.DbConnection;
using CoreLayer.Interfaces.RepositoryInterfaces;
using CoreLayer.Models;
using Microsoft.EntityFrameworkCore;

namespace AuthServiceInfrastucture.Repositories;

public class RefreshTokenRepository : IRefreshTokenRepository
{
    private readonly AuthDbContext _db;

    public RefreshTokenRepository(AuthDbContext db) => _db = db;

    public async Task<RefreshToken?> GetByTokenAsync(string? token)
        => await _db.RefreshTokens
            .Include(r => r.User)
            .FirstOrDefaultAsync(r => r.Token == token);

    public async Task AddAsync(RefreshToken token)
    {
        await _db.RefreshTokens.AddAsync(token);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(RefreshToken token)
    {
        _db.RefreshTokens.Update(token);
        await _db.SaveChangesAsync();
    }
}