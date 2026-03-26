using System.ComponentModel.DataAnnotations;

namespace wall_aca_backend.Entities;

public class Comment
{
    public Guid Id { get; set; }
    public Guid PostId { get; set; }
    public Post Post { get; set; }
    
    public Guid AuthorId { get; set; }
    public User Author { get; set; }
    
    [Required]
    [MaxLength(200)]
    public string Content { get; set; }
    public DateTime CreateAt { get; set; } = DateTime.UtcNow;
}