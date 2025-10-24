using System.ComponentModel;

namespace CoreLayer.DTOs.AuthDto;

public class RegisterDto
{
    [DefaultValue("")]
    public string? UserName { get; set; }
    [DefaultValue("")]
    public string? Email { get; set; }
    [DefaultValue("")]
    public string? Password { get; set; }
}