namespace wall_aca_backend.Dtos.Auth;

public class UserDto
{
    public Guid Id { get; set; }
    public string Username { get; set; }
    public string Role { get; set; }
    public DateTime CreateAt { get; set; } = DateTime.UtcNow;
}