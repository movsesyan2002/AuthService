namespace CoreLayer.DTOs.AuthDto;

public class AuthResponseDto
{
    public string? AccessToken { get; set; }
    public string? RefreshToken { get; set; }
    public string? Role { get; set; }
    public string? UserName { get; set; }
}