using Microsoft.EntityFrameworkCore;
using Mini_Eccomerce.Models;

namespace Mini_Eccomerce.Data
{
    public class EccomerceDbContext : DbContext
    {

        public EccomerceDbContext(DbContextOptions<EccomerceDbContext> options) : base(options)
        {
        }


        public DbSet<UserModel> Users { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Color> Colors { get; set; }
        public DbSet<ProductColors> ProductColors { get; set; }

        public DbSet<Size> Sizes { get; set; }

        public DbSet<ProductSize> ProductSizes { get; set; }

        public DbSet<PendingRegisterRequests> PendingRegisterRequests { get; set; }

        public DbSet<ImageModel> Images { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<UserModel>().ToTable("Users");

            modelBuilder.Entity<PendingRegisterRequests>().ToTable("PendingRequests");

            modelBuilder.Entity<Category>().HasMany(c => c.products).WithOne(p => p.category).HasForeignKey(p => p.categoryId).OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Category>().ToTable("Category");


            modelBuilder.Entity<Product>().HasKey(p => p.productId);
            modelBuilder.Entity<Product>().ToTable("Products");

            modelBuilder.Entity<Color>().HasKey(c => c.colorId);
            modelBuilder.Entity<Color>().ToTable("Colors");


            modelBuilder.Entity<Size>().HasKey(s => s.sizeId);
            modelBuilder.Entity<Size>().ToTable("Sizes");

            modelBuilder.Entity<ImageModel>().ToTable("Images");

            modelBuilder.Entity<ProductColors>().ToTable("ProductColor");

            modelBuilder.Entity<ProductSize>().ToTable("ProductSize");


            modelBuilder.Entity<ProductColors>().HasKey(pc => new { pc.ProductId, pc.ColorId });
            modelBuilder.Entity<ProductColors>().HasOne(pc => pc.Color).WithMany(c => c.productColors).HasForeignKey(pc => pc.ColorId);
            modelBuilder.Entity<ProductColors>().HasOne(pc => pc.Product).WithMany(p => p.productColors).HasForeignKey(pc => pc.ProductId);
            modelBuilder.Entity<ProductColors>().HasOne(pc => pc.Image).WithMany(i => i.productColors).HasForeignKey(pc => pc.ImageId);


            modelBuilder.Entity<ProductSize>().HasKey(ps => new { ps.productId ,ps.sizeId});
            modelBuilder.Entity<ProductSize>().HasOne(ps => ps.Size).WithMany(s => s.productSizes).HasForeignKey(ps => ps.sizeId);
            modelBuilder.Entity<ProductSize>().HasOne(ps => ps.Product).WithMany(p => p.productSizes).HasForeignKey(ps => ps.productId);


            modelBuilder.Entity<Product>().HasOne(p => p.Image).WithMany(i => i.products).HasForeignKey(p => p.ImageId);
            
        }
    }
}

