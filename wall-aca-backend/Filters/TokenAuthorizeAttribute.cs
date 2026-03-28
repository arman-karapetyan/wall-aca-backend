using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using wall_aca_backend.Models;
using wall_aca_backend.Services.Token;

namespace wall_aca_backend.Filters;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class TokenAuthorizeAttribute : Attribute, IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var authorizationHeader = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault();
        if (string.IsNullOrWhiteSpace(authorizationHeader))
        {
            context.Result = new JsonResult(ApiResponse.Fail("Authorization Token not provided."));
            return;
        }

        var token = authorizationHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase)
            ? authorizationHeader["Bearer ".Length..].Trim()
            : authorizationHeader.Trim();


        if (string.IsNullOrWhiteSpace(token))
        {
            context.Result = new JsonResult(ApiResponse.Fail("Authorization Token not provided."));
            return;
        }
        
        var tokenService = context.HttpContext.RequestServices.GetRequiredService<ITokenService>();
        var principal = tokenService.ValidateToken(token);
        if (principal == null)
        {
            context.Result = new JsonResult(ApiResponse.Fail("Invalid or expired token."));
            return;
        }

        context.HttpContext.User = principal;
        await next();
    }
}