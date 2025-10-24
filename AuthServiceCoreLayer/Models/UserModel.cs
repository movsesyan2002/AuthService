using System.ComponentModel.DataAnnotations;

namespace CoreLayer.Models;

public class UserModel
{
    [Key]
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string? UserName { get; set; } 

    [Required, MaxLength(256)]
    public string? Email { get; set; }

    [Required]
    public byte[]? PasswordHash { get; set; }

    [Required]
    public byte[]? PasswordSalt { get; set; } 
    
    [Required]
    public string Role { get; set; } = "User";

    public ICollection<RefreshToken>? RefreshTokens { get; set; }
}