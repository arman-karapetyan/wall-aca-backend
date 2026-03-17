using Microsoft.EntityFrameworkCore;
using wall_aca_backend.Entities;

namespace wall_aca_backend.Data;

public class AppDbContext : DbContext
{
    public DbSet<User> Users => Set<User>();
    public DbSet<AuthToken> Tokens => Set<AuthToken>();

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder
            .Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                entity.Property(e => e.Username).IsRequired().HasMaxLength(20);
                entity.Property(e => e.RoleFlags).HasDefaultValue(1);
                entity.Property(e => e.CreateAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity
                    .HasMany(e => e.Tokens)
                    .WithOne(e => e.User)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

        modelBuilder
            .Entity<AuthToken>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                entity.Property(e => e.Value).IsRequired().HasMaxLength(512);
                entity.Property(e => e.IpAddress).HasMaxLength(64);
                entity.Property(e => e.UserAgent).HasMaxLength(256);
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity.Property(e => e.ExpiresAt).IsRequired();
            });
    }
}