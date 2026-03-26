namespace wall_aca_backend.Entities;

public class PostLike
{
    public Guid UserId { get; set; }
    public User User { get; set; }
    
    public Guid PostId { get; set; }
    public Post Post { get; set; }

    public DateTime CreateAt { get; set; } = DateTime.UtcNow;
}