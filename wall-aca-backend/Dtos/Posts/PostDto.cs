namespace wall_aca_backend.Dtos.Posts;

public class PostDto
{
    public Guid Id { get; set; }
    public Guid AuthorId { get; set; }
    public string AuthorName { get; set; }
    public string Content { get; set; }
    public DateTime CreateAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdateAt { get; set; }
    public int LikesCount { get; set; }
    public int CommentsCount { get; set; }
    
    public ICollection<CommentDto> Comments { get; set; }
}