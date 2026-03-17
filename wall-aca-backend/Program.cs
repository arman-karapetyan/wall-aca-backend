using Microsoft.EntityFrameworkCore;
using wall_aca_backend.Data;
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

        builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();
        builder.Services.AddScoped<ITokenService, CustomTokenService>();
        builder.Services.AddHttpContextAccessor();
        
        // Add services to the container.
        builder.Services.AddAuthorization();

        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        builder.Services.AddControllers();

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();

        app.UseAuthorization();
        app.MapControllers();
        app.Run();
    }
}