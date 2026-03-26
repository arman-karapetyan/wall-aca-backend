using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using wall_aca_backend.Data;
using wall_aca_backend.Filters;
using wall_aca_backend.Middleware;
using wall_aca_backend.Services.Password;
using wall_aca_backend.Services.Token;
using wall_aca_backend.Settings;

namespace wall_aca_backend;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.Configure<TokenSettings>(builder.Configuration.GetSection("TokenSettings"));

        var dbSection = builder.Configuration.GetSection("Database");
        var provider = dbSection.GetValue<string>("Provider") ?? "Sqlite";
        var connectionString = dbSection.GetSection("Sqlite")["ConnectionString"];

        builder.Services.AddDbContext<AppDbContext>(options =>
        {
            if (string.Equals(provider, "Sqlite", StringComparison.OrdinalIgnoreCase))
            {
                options.UseSqlite(connectionString);
            }
            else
            {
                throw new Exception("Provider not supported");
            }
        });

        builder.Services.AddAutoMapper(Assembly.GetExecutingAssembly());
        builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();
        builder.Services.AddScoped<ITokenService, CustomTokenService>();
        builder.Services.AddHttpContextAccessor();


        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1",
                new()
                {
                    Title = "wall-aca-backend",
                    Version = "v1",
                    Description = "Posts backend"
                });

            options.AddSecurityDefinition("Token", new OpenApiSecurityScheme
            {
                Description =
                    "Custom token. Send token in Authorization header. Example: \"Authorization: your-token\"",
                Name = "Authorization",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.ApiKey,
                Scheme = "Token"
            });
            options.OperationFilter<SwaggerAuthOperationFilter>();
            options.SchemaFilter<EnumSchemaFilter>();
        });

        builder.Services.AddControllers();

        var app = builder.Build();
        app.UseMiddleware<ExceptionHandlingMiddleware>();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();

        app.MapControllers();
        app.Run();
    }
}