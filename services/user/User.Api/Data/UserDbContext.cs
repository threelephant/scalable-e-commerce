using Microsoft.EntityFrameworkCore;
using User.Api.Models;

namespace User.Api.Data;

public class UserDbContext : DbContext
{
    public UserDbContext(DbContextOptions<UserDbContext> options) : base(options)
    {
    }

    public DbSet<UserEntity> Users => Set<UserEntity>();
    public DbSet<Profile> Profiles => Set<Profile>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User configuration
        modelBuilder.Entity<UserEntity>(entity =>
        {
            entity.ToTable("users");
            
            entity.HasKey(u => u.Id);
            
            entity.Property(u => u.Id)
                .HasColumnName("id");
            
            entity.Property(u => u.Email)
                .HasColumnName("email")
                .HasMaxLength(255)
                .IsRequired();
            
            entity.HasIndex(u => u.Email)
                .IsUnique();
            
            entity.Property(u => u.PasswordHash)
                .HasColumnName("password_hash")
                .HasMaxLength(255)
                .IsRequired();
            
            entity.Property(u => u.CreatedAt)
                .HasColumnName("created_at")
                .HasDefaultValueSql("NOW()");
            
            entity.Property(u => u.UpdatedAt)
                .HasColumnName("updated_at")
                .HasDefaultValueSql("NOW()");
        });

        // Profile configuration
        modelBuilder.Entity<Profile>(entity =>
        {
            entity.ToTable("profiles");
            
            entity.HasKey(p => p.UserId);
            
            entity.Property(p => p.UserId)
                .HasColumnName("user_id");
            
            entity.Property(p => p.FirstName)
                .HasColumnName("first_name")
                .HasMaxLength(100);
            
            entity.Property(p => p.LastName)
                .HasColumnName("last_name")
                .HasMaxLength(100);
            
            entity.Property(p => p.Phone)
                .HasColumnName("phone")
                .HasMaxLength(20);
            
            entity.Property(p => p.CreatedAt)
                .HasColumnName("created_at")
                .HasDefaultValueSql("NOW()");
            
            entity.Property(p => p.UpdatedAt)
                .HasColumnName("updated_at")
                .HasDefaultValueSql("NOW()");

            // Relationship with User
            entity.HasOne(p => p.User)
                .WithOne(u => u.Profile)
                .HasForeignKey<Profile>(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // RefreshToken configuration
        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.ToTable("refresh_tokens");
            
            entity.HasKey(r => r.Id);
            
            entity.Property(r => r.Id)
                .HasColumnName("id");
            
            entity.Property(r => r.UserId)
                .HasColumnName("user_id")
                .IsRequired();
            
            entity.Property(r => r.TokenHash)
                .HasColumnName("token_hash")
                .HasMaxLength(255)
                .IsRequired();
            
            entity.Property(r => r.ExpiresAt)
                .HasColumnName("expires_at")
                .IsRequired();
            
            entity.Property(r => r.RevokedAt)
                .HasColumnName("revoked_at");
            
            entity.Property(r => r.CreatedAt)
                .HasColumnName("created_at")
                .HasDefaultValueSql("NOW()");

            // Relationship with User
            entity.HasOne(r => r.User)
                .WithMany(u => u.RefreshTokens)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
