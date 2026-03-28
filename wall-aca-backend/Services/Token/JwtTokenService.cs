using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using wall_aca_backend.Entities;
using wall_aca_backend.Settings;
using wall_aca_backend.Utilities;

namespace wall_aca_backend.Services.Token;

public class JwtTokenService : ITokenService
{
    private const string AuthenticationType = "Jwt";

    private readonly TokenSettings _tokenSettings;
    private readonly JwtSettings _jwtSettings;
    private readonly SymmetricSecurityKey _signingKey;
    private readonly TokenValidationParameters _tokenValidationParameters;

    public JwtTokenService(IOptions<TokenSettings> tokenSettings, IOptions<JwtSettings> jwtSettings)
    {
        _tokenSettings = tokenSettings.Value;
        _jwtSettings = jwtSettings.Value;

         _signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.SigningKey));
        _tokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = _jwtSettings.Issuer,

            ValidateAudience = true,
            ValidAudience = _jwtSettings.Audience,

            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = _signingKey,

            NameClaimType = ClaimTypes.Name,
            RoleClaimType = ClaimTypes.Role
        };
    }

    public Task<(string Token, DateTime Expiration)> GenerateTokenAsync(User user, CancellationToken cancellationToken)
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
        };

        var roleFlags = (RoleFlags)user.RoleFlags;
        foreach (var role in roleFlags.GetIndividualRoles())
        {
            claims.Add(new Claim(ClaimTypes.Role, role.ToString()));
        }

        var expiration = DateTime.UtcNow.AddMinutes(_tokenSettings.AccessTokenMinutes);
        var signingCredentials = new SigningCredentials(_signingKey, SecurityAlgorithms.HmacSha256);
        var jwt = new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            claims: claims,
            expires: expiration,
            signingCredentials: signingCredentials);
        
        var token = new JwtSecurityTokenHandler().WriteToken(jwt);
        return Task.FromResult((token, expiration));
    }

    public ClaimsPrincipal? ValidateToken(string token)
    {
        var tokenHandler = new JwtSecurityTokenHandler();

        try
        {
            var principal = tokenHandler.ValidateToken(token, _tokenValidationParameters, out var securityToken);
            if (securityToken is not JwtSecurityToken)
            {
                return null;
            }

            return new ClaimsPrincipal(new ClaimsIdentity(principal.Claims, AuthenticationType));
        }
        catch (Exception e)
        {
            return null;
        }
    }
}