using System.Security.Claims;

namespace wall_aca_backend.Utilities;

public static class UserClaimsExtensions
{
    public static Guid? GetCurrentUserId(this ClaimsPrincipal user)
    {
        var claim = user.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
        return claim != null && Guid.TryParse(claim.Value, out var userId) ? userId : null;
    }
}