using CoreLayer.Models;

namespace CoreLayer.Interfaces.RepositoryInterfaces;

public interface IRefreshTokenRepository
{ 
        Task<RefreshToken?> GetByTokenAsync(string? token);
        Task AddAsync(RefreshToken token);
        Task UpdateAsync(RefreshToken token);
}