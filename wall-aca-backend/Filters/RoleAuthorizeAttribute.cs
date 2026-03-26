using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using wall_aca_backend.Models;
using wall_aca_backend.Utilities;

namespace wall_aca_backend.Filters;

public class RoleAuthorizeAttribute : Attribute, IAsyncActionFilter
{
    private readonly RoleFlags[] _roles;

    public RoleAuthorizeAttribute(params RoleFlags[] roles)
    {
        _roles = roles ?? throw new ArgumentNullException(nameof(roles));
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var user = context.HttpContext.User;
        if (!(user.Identity?.IsAuthenticated ?? false))
        {
            context.Result = new JsonResult(ApiResponse.Fail("Authentication required."));
            return;
        }

        if (_roles.Length > 0 && !_roles.Any(role => user.IsInRole(role.ToString())))
        {
            context.Result = new JsonResult(ApiResponse.Fail("You are not allowed to perform this action."));
            return;
        }

        await next();
    }
}