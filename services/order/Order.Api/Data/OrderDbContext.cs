using Microsoft.EntityFrameworkCore;
using Order.Api.Models;

namespace Order.Api.Data;

public class OrderDbContext : DbContext
{
    public OrderDbContext(DbContextOptions<OrderDbContext> options) : base(options)
    {
    }

    public DbSet<OrderEntity> Orders => Set<OrderEntity>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Order configuration
        modelBuilder.Entity<OrderEntity>(entity =>
        {
            entity.ToTable("orders");

            entity.HasKey(o => o.Id);

            entity.Property(o => o.Id)
                .HasColumnName("id");

            entity.Property(o => o.UserId)
                .HasColumnName("user_id")
                .IsRequired();

            entity.HasIndex(o => o.UserId);

            entity.Property(o => o.Status)
                .HasColumnName("status")
                .HasConversion<string>()
                .HasMaxLength(30)
                .IsRequired();

            entity.Property(o => o.Total)
                .HasColumnName("total")
                .HasPrecision(18, 2)
                .IsRequired();

            entity.Property(o => o.Currency)
                .HasColumnName("currency")
                .HasMaxLength(3)
                .IsRequired();

            entity.Property(o => o.PaymentId)
                .HasColumnName("payment_id");

            entity.Property(o => o.CreatedAt)
                .HasColumnName("created_at")
                .HasDefaultValueSql("NOW()");

            entity.Property(o => o.UpdatedAt)
                .HasColumnName("updated_at");

            // Relationship to items
            entity.HasMany(o => o.Items)
                .WithOne(i => i.Order)
                .HasForeignKey(i => i.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // OrderItem configuration
        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.ToTable("order_items");

            entity.HasKey(i => i.Id);

            entity.Property(i => i.Id)
                .HasColumnName("id");

            entity.Property(i => i.OrderId)
                .HasColumnName("order_id")
                .IsRequired();

            entity.Property(i => i.Sku)
                .HasColumnName("sku")
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(i => i.Name)
                .HasColumnName("name")
                .HasMaxLength(255)
                .IsRequired();

            entity.Property(i => i.Quantity)
                .HasColumnName("quantity")
                .IsRequired();

            entity.Property(i => i.UnitPrice)
                .HasColumnName("unit_price")
                .HasPrecision(18, 2)
                .IsRequired();

            entity.Property(i => i.ImageUrl)
                .HasColumnName("image_url")
                .HasMaxLength(500);
        });
    }
}
