namespace wall_aca_backend.Dtos.Posts;

public class CommentDto
{
    public Guid Id { get; set; }
    public string AuthorName { get; set; }
    public string Content { get; set; }
    public DateTime CreateAt { get; set; } = DateTime.UtcNow;
}