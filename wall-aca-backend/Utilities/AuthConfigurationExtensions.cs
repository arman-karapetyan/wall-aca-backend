using Microsoft.OpenApi.Models;
using wall_aca_backend.Filters;
using wall_aca_backend.Services.Token;
using wall_aca_backend.Settings;

namespace wall_aca_backend.Utilities;

public static class AuthConfigurationExtensions
{
    public static IServiceCollection AddConfiguredAuth(this IServiceCollection services,
        IConfigurationManager configurationManager)
    {
        var authType = configurationManager.GetSection("Authentication").GetValue<string>("Type") ??
                       throw new InvalidOperationException("Authentication type not configured");

        if (authType.Equals(AuthTypes.Jwt, StringComparison.OrdinalIgnoreCase))
        {
            services.AddScoped<ITokenService, JwtTokenService>();
        }
        else
        {
            services.AddScoped<ITokenService, CustomTokenService>();
        }

        return services;
    }

    public static IServiceCollection AddConfiguredSwaggerAuth(this IServiceCollection services,
        IConfigurationManager configurationManager)
    {
        var authType = configurationManager.GetSection("Authentication").GetValue<string>("Type") ??
                       throw new InvalidOperationException("Authentication type not configured");

        var useJwt = authType.Equals(AuthTypes.Jwt, StringComparison.OrdinalIgnoreCase);
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1",
                new()
                {
                    Title = "wall-aca-backend",
                    Version = "v1",
                    Description = "Posts backend"
                });


            if (useJwt)
            {
                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Description = "JWT token. Example: \"Bearer eyJhGci0i...\"",
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT"
                });
            }
            else
            {
                options.AddSecurityDefinition("Token", new OpenApiSecurityScheme
                {
                    Description =
                        "Custom token. Send token in Authorization header. Example: \"Authorization: your-token\"",
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Token"
                });
            }

            options.OperationFilter<SwaggerAuthOperationFilter>();
            options.SchemaFilter<EnumSchemaFilter>();
        });
        return services;
    }
}