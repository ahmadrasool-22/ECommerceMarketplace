using ECommerceMarketplace.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ECommerceMarketplace.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<WishlistItem> WishlistItems { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<SellerRequest> SellerRequests { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // =========================================================================
            // 1. Table Names
            // =========================================================================
            modelBuilder.Entity<Category>().ToTable("Categories");
            modelBuilder.Entity<Product>().ToTable("Products");
            modelBuilder.Entity<CartItem>().ToTable("CartItems");
            modelBuilder.Entity<Order>().ToTable("Orders");
            modelBuilder.Entity<OrderItem>().ToTable("OrderItems");
            modelBuilder.Entity<WishlistItem>().ToTable("WishlistItems");
            modelBuilder.Entity<Review>().ToTable("Reviews");
            modelBuilder.Entity<SellerRequest>().ToTable("SellerRequests");

            // =========================================================================
            // 2. ApplicationUser Configuration
            // =========================================================================
            modelBuilder.Entity<ApplicationUser>(entity =>
            {
                entity.Property(u => u.FullName).IsRequired().HasMaxLength(100);
                entity.Property(u => u.Address).HasMaxLength(250);
                entity.Property(u => u.City).HasMaxLength(100);
                entity.Property(u => u.PostalCode).HasMaxLength(20);
            });

            // =========================================================================
            // 3. Category Configuration & Relationships
            // =========================================================================
            modelBuilder.Entity<Category>(entity =>
            {
                entity.Property(c => c.Name).IsRequired().HasMaxLength(100);
                entity.Property(c => c.Description).HasMaxLength(500);
                entity.Property(c => c.ImageUrl).HasMaxLength(500);

                // Category -> Product (1-to-Many, Restrict delete to prevent cascade deletion of products)
                entity.HasMany(c => c.Products)
                      .WithOne(p => p.Category)
                      .HasForeignKey(p => p.CategoryId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // =========================================================================
            // 4. Product Configuration & Relationships
            // =========================================================================
            modelBuilder.Entity<Product>(entity =>
            {
                entity.Property(p => p.Name).IsRequired().HasMaxLength(150);
                entity.Property(p => p.Description).IsRequired().HasMaxLength(2000);
                entity.Property(p => p.Price).HasPrecision(18, 2);
                entity.Property(p => p.ImageUrl).HasMaxLength(500);

                // Index on SellerId for fast seller catalog queries
                entity.HasIndex(p => p.SellerId);

                // ApplicationUser (Seller) -> Product (1-to-Many, Restrict delete)
                entity.HasOne(p => p.Seller)
                      .WithMany(u => u.Products)
                      .HasForeignKey(p => p.SellerId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // =========================================================================
            // 5. Order Configuration & Relationships
            // =========================================================================
            modelBuilder.Entity<Order>(entity =>
            {
                entity.Property(o => o.OrderNumber).IsRequired().HasMaxLength(50);
                entity.HasIndex(o => o.OrderNumber).IsUnique();

                entity.Property(o => o.TotalAmount).HasPrecision(18, 2);
                entity.Property(o => o.ShippingAddress).IsRequired().HasMaxLength(250);
                entity.Property(o => o.City).IsRequired().HasMaxLength(100);
                entity.Property(o => o.PostalCode).IsRequired().HasMaxLength(20);
                entity.Property(o => o.PhoneNumber).IsRequired().HasMaxLength(30);
                entity.Property(o => o.CustomerNotes).HasMaxLength(500);
                entity.Property(o => o.CancellationReason).HasMaxLength(500);

                // ApplicationUser (Customer) -> Order (1-to-Many, Restrict delete)
                entity.HasOne(o => o.Customer)
                      .WithMany(u => u.Orders)
                      .HasForeignKey(o => o.CustomerId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // =========================================================================
            // 6. OrderItem Configuration & Relationships
            // =========================================================================
            modelBuilder.Entity<OrderItem>(entity =>
            {
                entity.Property(oi => oi.ProductName).IsRequired().HasMaxLength(150);
                entity.Property(oi => oi.ProductImageUrl).HasMaxLength(500);
                entity.Property(oi => oi.UnitPrice).HasPrecision(18, 2);
                entity.Property(oi => oi.SubTotal).HasPrecision(18, 2);

                // Order -> OrderItem (1-to-Many, Cascade delete when Order is removed)
                entity.HasOne(oi => oi.Order)
                      .WithMany(o => o.OrderItems)
                      .HasForeignKey(oi => oi.OrderId)
                      .OnDelete(DeleteBehavior.Cascade);

                // Product -> OrderItem (1-to-Many, Restrict delete to preserve historical order items)
                entity.HasOne(oi => oi.Product)
                      .WithMany(p => p.OrderItems)
                      .HasForeignKey(oi => oi.ProductId)
                      .OnDelete(DeleteBehavior.Restrict);

                // ApplicationUser (Seller) -> OrderItem (1-to-Many, Restrict delete to preserve seller history)
                entity.HasOne(oi => oi.Seller)
                      .WithMany()
                      .HasForeignKey(oi => oi.SellerId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // =========================================================================
            // 7. CartItem Configuration & Relationships
            // =========================================================================
            modelBuilder.Entity<CartItem>(entity =>
            {
                // Unique Composite Index: prevents duplicate cart rows for the same customer and product
                entity.HasIndex(ci => new { ci.CustomerId, ci.ProductId }).IsUnique();

                // ApplicationUser (Customer) -> CartItem (1-to-Many, Cascade delete)
                entity.HasOne(ci => ci.Customer)
                      .WithMany(u => u.CartItems)
                      .HasForeignKey(ci => ci.CustomerId)
                      .OnDelete(DeleteBehavior.Cascade);

                // Product -> CartItem (1-to-Many, Cascade delete if product removed)
                entity.HasOne(ci => ci.Product)
                      .WithMany(p => p.CartItems)
                      .HasForeignKey(ci => ci.ProductId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // =========================================================================
            // 8. WishlistItem Configuration & Relationships
            // =========================================================================
            modelBuilder.Entity<WishlistItem>(entity =>
            {
                // Unique Composite Index: prevents duplicate wishlist entries
                entity.HasIndex(wi => new { wi.CustomerId, wi.ProductId }).IsUnique();

                // ApplicationUser (Customer) -> WishlistItem (1-to-Many, Cascade delete)
                entity.HasOne(wi => wi.Customer)
                      .WithMany(u => u.WishlistItems)
                      .HasForeignKey(wi => wi.CustomerId)
                      .OnDelete(DeleteBehavior.Cascade);

                // Product -> WishlistItem (1-to-Many, Cascade delete)
                entity.HasOne(wi => wi.Product)
                      .WithMany(p => p.WishlistItems)
                      .HasForeignKey(wi => wi.ProductId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // =========================================================================
            // 9. Review Configuration & Relationships
            // =========================================================================
            modelBuilder.Entity<Review>(entity =>
            {
                entity.Property(r => r.Comment).IsRequired().HasMaxLength(1000);

                // Unique Composite Index: ensures one review per customer per product
                entity.HasIndex(r => new { r.CustomerId, r.ProductId }).IsUnique();

                // ApplicationUser (Customer) -> Review (1-to-Many, Restrict delete)
                entity.HasOne(r => r.Customer)
                      .WithMany(u => u.Reviews)
                      .HasForeignKey(r => r.CustomerId)
                      .OnDelete(DeleteBehavior.Restrict);

                // Product -> Review (1-to-Many, Cascade delete if product is deleted)
                entity.HasOne(r => r.Product)
                      .WithMany(p => p.Reviews)
                      .HasForeignKey(r => r.ProductId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // =========================================================================
            // 10. SellerRequest Configuration & Relationships
            // =========================================================================
            modelBuilder.Entity<SellerRequest>(entity =>
            {
                entity.Property(sr => sr.StoreName).IsRequired().HasMaxLength(100);
                entity.Property(sr => sr.StoreDescription).IsRequired().HasMaxLength(1000);
                entity.Property(sr => sr.Reason).IsRequired().HasMaxLength(1000);
                entity.Property(sr => sr.AdminFeedback).HasMaxLength(500);

                // ApplicationUser -> SellerRequest (1-to-Many, Cascade delete)
                entity.HasOne(sr => sr.User)
                      .WithMany(u => u.SellerRequests)
                      .HasForeignKey(sr => sr.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
