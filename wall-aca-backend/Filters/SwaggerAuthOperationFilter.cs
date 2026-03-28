using Microsoft.Extensions.Options;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using wall_aca_backend.Settings;

namespace wall_aca_backend.Filters;

public class SwaggerAuthOperationFilter : IOperationFilter
{
    private readonly string _securitySchemeId;

    public SwaggerAuthOperationFilter(IOptions<AuthSettings> authSettings)
    {
        _securitySchemeId = string.Equals(authSettings.Value.Type, AuthTypes.Jwt, StringComparison.OrdinalIgnoreCase)
            ? "Bearer"
            : "Token";
    }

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
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = _securitySchemeId }
            }] = Array.Empty<string>()
        });
    }
}