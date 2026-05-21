using Microsoft.EntityFrameworkCore;
using wall_aca_backend.Data;
using wall_aca_backend.Settings;

namespace wall_aca_backend.Utilities;

public static class DatabaseConfigurationExtensions
{
    public static IServiceCollection AddConfiguredDatabase(this IServiceCollection services,
        IConfiguration configuration)
    {
        var databaseSettings = configuration.GetSection("Database").Get<DatabaseSettings>() ?? new DatabaseSettings();
        var connectionString = ResolveConnectionString();

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("Database connection string not configured");
        }
        
        services.AddDbContext<AppDbContext>(options =>
        {
            options.UseNpgsql(connectionString);
        });        
        
        return services;
    }

    private static string ResolveConnectionString()
    {
        var databaseUrl = Environment.GetEnvironmentVariable("DATABASE_URL");

        if (string.IsNullOrWhiteSpace(databaseUrl))
        {
            return null;
        }

        return ConvertDatabaseUrlToNpqsqlConnectionString(databaseUrl);
    }

    private static string ConvertDatabaseUrlToNpqsqlConnectionString(string databaseUrl)
    {
        var uri = new Uri(databaseUrl);
        var userInfo = uri.UserInfo.Split(':', 2);
        var username = Uri.UnescapeDataString(userInfo[0]);
        var password = userInfo.Length > 1 ? Uri.UnescapeDataString(userInfo[1]) : string.Empty;
        var database = uri.AbsolutePath.TrimStart('/');

        var str =
            $"Host={uri.Host};Post={uri.Port};Username={username};Password={password};Database={database};SSL Mode=Require; Trust Server Certificate=true;";
        Console.WriteLine(str);
        return
            $"Host={uri.Host};Post={uri.Port};Username={username};Password={password};Database={database};SSL Mode=Require; Trust Server Certificate=true;";
    }
    
    public static WebApplication ApplyConfiguredMigrations(this WebApplication app)
    {

        using var scope = app.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        if (dbContext.Database.IsNpgsql())
        {
            dbContext.Database.EnsureCreated();
        }
        else
        {
            dbContext.Database.Migrate();
        }

        return app;
    }   
}