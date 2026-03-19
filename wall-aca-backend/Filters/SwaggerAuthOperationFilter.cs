using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace wall_aca_backend.Filters;

public class SwaggerAuthOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        context.ApiDescription.TryGetMethodInfo(out var methodInfo);
        if (methodInfo == null)
        {
            return;
        }

        var controllerAttrs = methodInfo.DeclaringType?.GetCustomAttributes(true) ?? Array.Empty<object>();
        var actionAttrs = methodInfo.GetCustomAttributes(true);
        var hasAuth = controllerAttrs.Concat(actionAttrs).Any(a =>
            a.GetType() == typeof(TokenAuthorizeAttribute) || a.GetType() == typeof(RoleAuthorizeAttribute));
        if (!hasAuth)
        {
            return;
        }

        operation.Security ??= new List<OpenApiSecurityRequirement>();
        operation.Security.Add(new OpenApiSecurityRequirement()
        {
            [new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Token" }
            }] = Array.Empty<string>()
        });
    }
}