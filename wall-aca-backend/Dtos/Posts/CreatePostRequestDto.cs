using System.ComponentModel.DataAnnotations;

namespace wall_aca_backend.Dtos.Posts;

public class CreatePostRequestDto
{
    [Required]
    [MinLength(1)]
    [MaxLength(1000)]
    public string Content { get; set; }
}