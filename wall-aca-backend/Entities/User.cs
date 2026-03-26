using System.ComponentModel.DataAnnotations;

namespace wall_aca_backend.Entities;

public class User
{
    public Guid Id { get; set; }

    [Required]
    [MaxLength(20)]
    public string Username { get; set; }
    
    [Required]
    public byte[] PasswordHash { get; set; }

    public int RoleFlags { get; set; }

    public DateTime CreateAt { get; set; } = DateTime.UtcNow;

    public ICollection<AuthToken> Tokens { get; set; } = new List<AuthToken>();
    public ICollection<Post> Posts { get; set; } = new List<Post>();
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    public ICollection<PostLike> PostLikes { get; set; } = new List<PostLike>();

    public static User Create(string username, byte[] passwordHash, int roleFlags)
    {
        return new User()
        {
            Username = username,
            PasswordHash = passwordHash,
            RoleFlags = roleFlags
        };
    }
}