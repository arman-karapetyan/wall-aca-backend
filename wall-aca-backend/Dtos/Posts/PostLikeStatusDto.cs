namespace wall_aca_backend.Dtos.Posts;

public class PostLikeStatusDto
{
    public Guid PostId { get; set; }
    public bool IsLiked { get; set; }
}