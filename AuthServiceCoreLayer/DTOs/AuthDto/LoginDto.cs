using System.ComponentModel;

namespace CoreLayer.DTOs.AuthDto;

public class LoginDto
{
    [DefaultValue("")]
    public string? UserNameOrEmail { get; set; }
    [DefaultValue("")]
    public string? Password { get; set; }
}