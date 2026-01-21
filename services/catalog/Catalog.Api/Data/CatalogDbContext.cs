using Catalog.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Api.Data;

public class CatalogDbContext : DbContext
{
    public CatalogDbContext(DbContextOptions<CatalogDbContext> options) : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<Category> Categories => Set<Category>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Category configuration
        modelBuilder.Entity<Category>(entity =>
        {
            entity.ToTable("categories");
            
            entity.HasKey(c => c.Id);
            
            entity.Property(c => c.Id)
                .HasColumnName("id");
            
            entity.Property(c => c.Name)
                .HasColumnName("name")
                .HasMaxLength(100)
                .IsRequired();
            
            entity.Property(c => c.Slug)
                .HasColumnName("slug")
                .HasMaxLength(100)
                .IsRequired();
            
            entity.HasIndex(c => c.Slug)
                .IsUnique();
            
            entity.Property(c => c.ParentId)
                .HasColumnName("parent_id");
            
            entity.Property(c => c.CreatedAt)
                .HasColumnName("created_at")
                .HasDefaultValueSql("NOW()");

            // Self-referencing relationship for hierarchical categories
            entity.HasOne(c => c.Parent)
                .WithMany(c => c.Children)
                .HasForeignKey(c => c.ParentId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Product configuration
        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("products");
            
            entity.HasKey(p => p.Id);
            
            entity.Property(p => p.Id)
                .HasColumnName("id");
            
            entity.Property(p => p.Sku)
                .HasColumnName("sku")
                .HasMaxLength(50)
                .IsRequired();
            
            entity.HasIndex(p => p.Sku)
                .IsUnique();
            
            entity.Property(p => p.Name)
                .HasColumnName("name")
                .HasMaxLength(200)
                .IsRequired();
            
            entity.Property(p => p.Description)
                .HasColumnName("description");
            
            entity.Property(p => p.Price)
                .HasColumnName("price")
                .HasPrecision(10, 2)
                .IsRequired();
            
            entity.Property(p => p.Currency)
                .HasColumnName("currency")
                .HasMaxLength(3)
                .HasDefaultValue("USD");
            
            entity.Property(p => p.CategoryId)
                .HasColumnName("category_id");
            
            entity.Property(p => p.ImageUrl)
                .HasColumnName("image_url")
                .HasMaxLength(500);
            
            entity.Property(p => p.Active)
                .HasColumnName("active")
                .HasDefaultValue(true);
            
            entity.Property(p => p.CreatedAt)
                .HasColumnName("created_at")
                .HasDefaultValueSql("NOW()");
            
            entity.Property(p => p.UpdatedAt)
                .HasColumnName("updated_at")
                .HasDefaultValueSql("NOW()");

            // Relationship with Category
            entity.HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.SetNull);
        });
    }
}
