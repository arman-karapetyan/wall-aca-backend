namespace wall_aca_backend.Dtos.Auth;

public class AuthResponseDto
{
    public string Token { get; set; }
    public DateTime Expires { get; set; }
}