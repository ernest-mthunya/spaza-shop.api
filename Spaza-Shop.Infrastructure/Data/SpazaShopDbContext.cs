using Microsoft.EntityFrameworkCore;
using Spaza_Shop.Domain.Product;
using Spaza_Shop.Domain.Shops;
using Spaza_Shop.Domain.Users;

namespace Spaza_Shop.Infrastructure.Data
{
    public class SpazaShopDbContext : DbContext
    {
        public SpazaShopDbContext(DbContextOptions<SpazaShopDbContext> options) : base(options) { }

        public DbSet<UserEntity> Users => Set<UserEntity>();
        public DbSet<ShopEntity> Shops => Set<ShopEntity>();
        public DbSet<ProductEntity> Products => Set<ProductEntity>();
        public DbSet<ShopProductEntity> ShopProducts => Set<ShopProductEntity>();
        public DbSet<ProductBarcode> ProductBarcodes => Set<ProductBarcode>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ShopEntity>()
                .HasOne(s => s.Owner)
                .WithMany(u => u.Shops)
                .HasForeignKey(s => s.OwnerId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ProductBarcode>()
                .HasOne(b => b.Product)
                .WithMany(p => p.Barcodes)
                .HasForeignKey(b => b.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ShopProductEntity>()
                .HasOne(sp => sp.Shop)
                .WithMany(s => s.ShopProducts)
                .HasForeignKey(sp => sp.ShopId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ShopProductEntity>()
                .HasOne(sp => sp.Product)
                .WithMany()
                .HasForeignKey(sp => sp.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ShopProductEntity>()
                .HasIndex(sp => new { sp.ShopId, sp.ProductId })
                .IsUnique();

            modelBuilder.Entity<ShopProductEntity>().Property(sp => sp.CostPrice).HasPrecision(18, 2);
            modelBuilder.Entity<ShopProductEntity>().Property(sp => sp.SellingPrice).HasPrecision(18, 2);
            modelBuilder.Entity<ShopProductEntity>().Property(sp => sp.ReorderLevel).HasPrecision(18, 2);
            modelBuilder.Entity<ProductEntity>().Property(p => p.PackageSize).HasPrecision(18, 2);
        }
    }
}