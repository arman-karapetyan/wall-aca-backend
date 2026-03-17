using System.ComponentModel.DataAnnotations;

namespace wall_aca_backend.Entities;

public class AuthToken
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    [Required]
    [MaxLength(512)] 
    public string Value { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    [Required]
    public DateTime ExpiresAt { get; set; }

    [MaxLength(64)]
    public string? IpAddress { get; set; }

    public string? UserAgent { get; set; }

    public bool IsRevoked { get; set; }
}