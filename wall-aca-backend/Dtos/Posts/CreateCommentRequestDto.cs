using System.ComponentModel.DataAnnotations;

namespace wall_aca_backend.Dtos.Posts;

public class CreateCommentRequestDto
{
    [Required]
    [MinLength(1)]
    [MaxLength(200)]
    public string Content { get; set; }
}