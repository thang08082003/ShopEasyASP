using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public class ShopEasyDbContext : DbContext
{
    public ShopEasyDbContext(DbContextOptions<ShopEasyDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductImage> ProductImages => Set<ProductImage>();
    public DbSet<ProductReview> ProductReviews => Set<ProductReview>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<WishlistItem> WishlistItems => Set<WishlistItem>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Category>(builder =>
        {
            builder.Property(c => c.Name).IsRequired().HasMaxLength(200);
            builder.Property(c => c.Slug).IsRequired().HasMaxLength(200);
            builder.HasIndex(c => c.Slug).IsUnique();
            builder.HasOne(c => c.ParentCategory)
                .WithMany(c => c.Children)
                .HasForeignKey(c => c.ParentCategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Product>(builder =>
        {
            builder.Property(p => p.Name).IsRequired().HasMaxLength(200);
            builder.Property(p => p.Slug).IsRequired().HasMaxLength(200);
            builder.HasIndex(p => p.Slug).IsUnique();
            builder.Property(p => p.Price).HasPrecision(18, 2);
        });

        modelBuilder.Entity<ProductReview>(builder =>
        {
            builder.Property(r => r.Rating).IsRequired();
            builder.Property(r => r.Comment).HasMaxLength(2000);
        });

        modelBuilder.Entity<User>(builder =>
        {
            builder.Property(u => u.Email).IsRequired().HasMaxLength(320);
            builder.HasIndex(u => u.Email).IsUnique();
            builder.Property(u => u.PasswordHash).IsRequired();
        });

        modelBuilder.Entity<CartItem>(builder =>
        {
            builder.HasIndex(ci => new { ci.UserId, ci.ProductId }).IsUnique();
        });

        modelBuilder.Entity<WishlistItem>(builder =>
        {
            builder.HasIndex(w => new { w.UserId, w.ProductId }).IsUnique();
        });

        modelBuilder.Entity<Order>(builder =>
        {
            builder.Property(o => o.OrderNumber).IsRequired().HasMaxLength(40);
            builder.Property(o => o.TotalAmount).HasPrecision(18, 2);
            builder.HasIndex(o => o.OrderNumber).IsUnique();
        });

        modelBuilder.Entity<OrderItem>(builder =>
        {
            builder.Property(oi => oi.UnitPrice).HasPrecision(18, 2);
        });
    }
}
