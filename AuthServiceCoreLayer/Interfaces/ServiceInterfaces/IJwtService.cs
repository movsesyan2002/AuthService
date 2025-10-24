using CoreLayer.Models;

namespace CoreLayer.Interfaces.ServiceInterfaces;

public interface IJwtService
{
    string CreateJwtToken(UserModel user);
    RefreshToken CreateRefreshToken();
}