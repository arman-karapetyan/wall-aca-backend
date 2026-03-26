using Microsoft.EntityFrameworkCore;
using wall_aca_backend.Entities;

namespace wall_aca_backend.Data;

public class AppDbContext : DbContext
{
    public DbSet<User> Users => Set<User>();
    public DbSet<AuthToken> Tokens => Set<AuthToken>();
    public DbSet<Post> Posts => Set<Post>();
    public DbSet<Comment> Comments => Set<Comment>();
    public DbSet<PostLike> PostLikes => Set<PostLike>();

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
                entity.HasMany(e => e.Posts).WithOne(p => p.Author).HasForeignKey(p => p.AuthorId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasMany(e => e.Comments).WithOne(c => c.Author).HasForeignKey(c => c.AuthorId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasMany(e => e.PostLikes).WithOne(l => l.User).HasForeignKey(l => l.UserId)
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

        modelBuilder.Entity<Post>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.Content).IsRequired().HasMaxLength(1000);
            entity.Property(e => e.CreateAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(e => e.Author).WithMany(u => u.Posts).HasForeignKey(e => e.AuthorId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasMany(e => e.Comments).WithOne(c => c.Post).HasForeignKey(c => c.PostId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasMany(e => e.Likes).WithOne(l => l.Post).HasForeignKey(l => l.PostId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Comment>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.Content).IsRequired().HasMaxLength(200);
            entity.Property(e => e.CreateAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.HasOne(e => e.Author).WithMany(u => u.Comments).HasForeignKey(e => e.AuthorId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Post).WithMany(p => p.Comments).HasForeignKey(e => e.PostId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<PostLike>(entity =>
        {
            entity.HasKey(l => new { l.UserId, l.PostId });
            entity.Property(l => l.UserId).IsRequired();
            entity.Property(l => l.PostId).IsRequired();
            entity.Property(l => l.CreateAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.HasOne(l => l.User).WithMany(u => u.PostLikes).HasForeignKey(l => l.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(l => l.Post).WithMany(p => p.Likes).HasForeignKey(l => l.PostId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}