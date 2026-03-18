using Microsoft.EntityFrameworkCore;
using ProductCatalog.Models;

namespace ProductCatalog.Data
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Product> Products { get; set; } = null!;
        public DbSet<ProductAttribute> ProductAttributes { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //Relationships
            modelBuilder.Entity<Product>()
                .HasMany(p => p.Attributes)
                .WithOne(a => a.Product)
                .HasForeignKey(a => a.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            //Precision for money columns
            modelBuilder.Entity<Product>()
                .Property(p => p.PricePerItem)
                .HasPrecision(18, 2);

            //Seed data
            modelBuilder.Entity<Product>().HasData(
                new Product { ProductId = 1, ProductName = "Wireless Headphones", PricePerItem = 79.99m, AverageCustomerRating = 4.7 },
                new Product { ProductId = 2, ProductName = "Mechanical Keyboard", PricePerItem = 129.99m, AverageCustomerRating = 4.5 },
                new Product { ProductId = 3, ProductName = "USB-C Hub", PricePerItem = 39.99m, AverageCustomerRating = 4.2 },
                new Product { ProductId = 4, ProductName = "Laptop Stand", PricePerItem = 49.99m, AverageCustomerRating = 4.8 },
                new Product { ProductId = 5, ProductName = "Webcam 1080p", PricePerItem = 89.99m, AverageCustomerRating = 3.9 }
            );

            modelBuilder.Entity<ProductAttribute>().HasData(
                // Wireless Headphones attributes
                new ProductAttribute { AttributeId = 1, ProductId = 1, AttributeName = "Color", AttributeValue = "Matte Black" },
                new ProductAttribute { AttributeId = 2, ProductId = 1, AttributeName = "Connectivity", AttributeValue = "Bluetooth 5.2" },
                new ProductAttribute { AttributeId = 3, ProductId = 1, AttributeName = "Battery Life", AttributeValue = "30 hours" },

                // Mechanical Keyboard attributes
                new ProductAttribute { AttributeId = 4, ProductId = 2, AttributeName = "Color", AttributeValue = "Space Gray" },
                new ProductAttribute { AttributeId = 5, ProductId = 2, AttributeName = "Switch Type", AttributeValue = "Cherry MX Brown" },
                new ProductAttribute { AttributeId = 6, ProductId = 2, AttributeName = "Layout", AttributeValue = "TKL" },

                // USB-C Hub attributes
                new ProductAttribute { AttributeId = 7, ProductId = 3, AttributeName = "Ports", AttributeValue = "7-in-1" },
                new ProductAttribute { AttributeId = 8, ProductId = 3, AttributeName = "Max Power", AttributeValue = "100W PD" },

                // Laptop Stand (no attributes – tests the empty-attribute path)

                // Webcam attributes
                new ProductAttribute { AttributeId = 9, ProductId = 5, AttributeName = "Resolution", AttributeValue = "1080p 60fps" },
                new ProductAttribute { AttributeId = 10, ProductId = 5, AttributeName = "Field of View", AttributeValue = "90°" }
            );
        }

    }
}
