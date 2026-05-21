using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using wall_aca_backend.Data;
using wall_aca_backend.Filters;
using wall_aca_backend.Middleware;
using wall_aca_backend.Services.Password;
using wall_aca_backend.Services.Token;
using wall_aca_backend.Settings;
using wall_aca_backend.Utilities;

namespace wall_aca_backend;

public class Program
{
    public static void Main(string[] args)
    {
        Environment.SetEnvironmentVariable("DOTNET_USE_POLLING_FILE_WATCHER", "true");
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.Configure<TokenSettings>(builder.Configuration.GetSection("TokenSettings"));
        builder.Services.Configure<AuthSettings>(builder.Configuration.GetSection("Authentication"));
        builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JwtSettings"));

        /*var dbSection = builder.Configuration.GetSection("Database");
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
        });*/

        builder.Services.AddConfiguredDatabase(builder.Configuration);


        builder.Services.Configure<DatabaseSettings>(builder.Configuration.GetSection("Database"));

        builder.Services.AddAutoMapper(Assembly.GetExecutingAssembly());
        builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();
        // builder.Services.AddScoped<ITokenService, CustomTokenService>();
        builder.Services.AddHttpContextAccessor();

        builder.Services.AddConfiguredAuth(builder.Configuration);


        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddConfiguredSwaggerAuth(builder.Configuration);

        builder.Services.AddControllers();

        var app = builder.Build();
        app.ApplyConfiguredMigrations();
        app.UseMiddleware<ExceptionHandlingMiddleware>();

        // Configure the HTTP request pipeline.
        // if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        if (!app.Environment.IsDevelopment())
        {
            app.UseHttpsRedirection();
        }

        app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));

        app.MapControllers();
        app.Run();
    }
}