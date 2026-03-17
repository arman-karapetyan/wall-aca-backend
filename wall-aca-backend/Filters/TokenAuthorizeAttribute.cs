using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using wall_aca_backend.Services.Token;

namespace wall_aca_backend.Filters;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class TokenAuthorizeAttribute : Attribute, IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var token = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault();
        if (string.IsNullOrWhiteSpace(token))
        {
            context.Result = new ForbidResult("Authorization header is missing or invalid.");
            return;
        }

        var tokenService = context.HttpContext.RequestServices.GetRequiredService<ITokenService>();
        var principal = tokenService.ValidateToken(token.Trim());
        if (principal == null)
        {
            context.Result = new ForbidResult("Invalid or expired token.");
            return;
        }

        context.HttpContext.User = principal;
        await next();
    }
}