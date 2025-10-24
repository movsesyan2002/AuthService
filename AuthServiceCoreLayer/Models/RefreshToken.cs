using System.ComponentModel.DataAnnotations;

namespace CoreLayer.Models;

public class RefreshToken
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string? Token { get; set; }

    [Required]
    public DateTime ExpiresAt { get; set; }

    public bool IsRevoked { get; set; } = false;

    [Required]
    public int UserId { get; set; }
    public UserModel? User { get; set; }

    public bool IsActive => !IsRevoked && DateTime.UtcNow <= ExpiresAt;
}