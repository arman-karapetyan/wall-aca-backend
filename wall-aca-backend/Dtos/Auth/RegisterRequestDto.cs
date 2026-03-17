using System.ComponentModel.DataAnnotations;

namespace wall_aca_backend.Dtos.Auth;

public class RegisterRequestDto
{
    [Required]
    [MinLength(3)]
    [MaxLength(20)]
    public string Username { get; set; }

    [Required]
    [MinLength(6)]
    [MaxLength(25)]
    public string Password { get; set; }
}