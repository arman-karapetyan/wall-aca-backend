using System.Security.Claims;
using wall_aca_backend.Entities;

namespace wall_aca_backend.Services.Token;

public interface ITokenService
{
    Task<(string Token, DateTime Expiration)> GenerateTokenAsync(User user, CancellationToken cancellationToken);
    ClaimsPrincipal? ValidateToken(string token);
}