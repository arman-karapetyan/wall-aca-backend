using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using wall_aca_backend.Data;
using wall_aca_backend.Entities;
using wall_aca_backend.Settings;
using wall_aca_backend.Utilities;

namespace wall_aca_backend.Services.Token;

public class CustomTokenService : ITokenService
{
    private const string AuthenticationType = "CustomToken";

    private readonly TokenSettings _tokenSettings;
    private readonly AppDbContext _dbContext;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CustomTokenService(IOptions<TokenSettings> tokenSettings, AppDbContext dbContext,
        IHttpContextAccessor httpContextAccessor)
    {
        _tokenSettings = tokenSettings.Value;
        _dbContext = dbContext;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<(string Token, DateTime Expiration)> GenerateTokenAsync(User user,
        CancellationToken cancellationToken)
    {
        var tokenId = Guid.NewGuid();
        var raw = $"{tokenId:N}:{user.Id:N}:{DateTime.UtcNow.Ticks}";
        var tokenValue = Convert.ToBase64String(Encoding.UTF8.GetBytes(raw));
        var expiration = DateTime.UtcNow.AddMinutes(_tokenSettings.AccessTokenMinutes);

        //Fake IP. Real IP: _httpContextAccessor.HttpContext?.Connection.RemoteIpAddress?.ToString()
        var ip = "0.0.0.0";
        var userAgent = _httpContextAccessor.HttpContext?.Request.Headers["User-Agent"].ToString();

        var authToken = new AuthToken
        {
            Id = tokenId,
            UserId = user.Id,
            Value = tokenValue,
            ExpiresAt = expiration,
            IpAddress = ip,
            UserAgent = userAgent,
            IsRevoked = false
        };

        _dbContext.Tokens.Add(authToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return (tokenValue, expiration);
    }


    public ClaimsPrincipal? ValidateToken(string token)
    {
        var now = DateTime.UtcNow;
        var authToken = _dbContext.Tokens
            .Where(t => t.Value == token && !t.IsRevoked && t.ExpiresAt > now)
            .Select(t => t)
            .Include(authToken => authToken.User)
            .FirstOrDefault();

        if (authToken?.User == null)
        {
            return null;
        }

        var claims = new List<Claim>()
        {
            new(ClaimTypes.NameIdentifier, authToken.User.Id.ToString()),
            new(ClaimTypes.Name, authToken.User.Username)
        };

        var roleFlags = (RoleFlags)authToken.User.RoleFlags;
        foreach (var role in roleFlags.GetIndividualRoles())
        {
            claims.Add(new Claim(ClaimTypes.Role, role.ToString()));
        }

        return new ClaimsPrincipal(new ClaimsIdentity(claims, AuthenticationType));
    }
}