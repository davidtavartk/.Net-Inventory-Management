using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<ProductType> ProductTypes { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Order> Orders { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed ProductTypes
            modelBuilder.Entity<ProductType>().HasData(
                new ProductType { TypeId = 1, TypeName = "electronics" },
                new ProductType { TypeId = 2, TypeName = "office suppliers" },
                new ProductType { TypeId = 3, TypeName = "car parts" }
            );

            // Seed Products
            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Laptop HP ProBook", Type = "electronics", Amount = 15, Color = "Silver", Description = "High-performance business laptop with 16GB RAM" },
                new Product { Id = 2, Name = "Wireless Mouse", Type = "electronics", Amount = 50, Color = "Black", Description = "Ergonomic wireless mouse with USB receiver" },
                new Product { Id = 3, Name = "Office Desk", Type = "office suppliers", Amount = 8, Color = "Brown", Description = "Wooden desk with storage drawers" },
                new Product { Id = 4, Name = "Printer Paper A4", Type = "office suppliers", Amount = 200, Color = "White", Description = "500 sheets per pack, premium quality" },
                new Product { Id = 5, Name = "Brake Pads", Type = "car parts", Amount = 25, Color = "Black", Description = "High-quality ceramic brake pads" },
                new Product { Id = 6, Name = "LED Monitor 24\"", Type = "electronics", Amount = 12, Color = "Black", Description = "Full HD IPS display with HDMI port" },
                new Product { Id = 7, Name = "Oil Filter", Type = "car parts", Amount = 40, Color = "Blue", Description = "Premium oil filter for various car models" }
            );

            // Seed Customers
            modelBuilder.Entity<Customer>().HasData(
                new Customer { CustomerID = 1, Name = "John Smith", Email = "john.smith@example.com", Phone = "+1-555-0101" },
                new Customer { CustomerID = 2, Name = "Emma Johnson", Email = "emma.j@example.com", Phone = "+1-555-0102" },
                new Customer { CustomerID = 3, Name = "Michael Brown", Email = "m.brown@example.com", Phone = "+1-555-0103" },
                new Customer { CustomerID = 4, Name = "Sarah Davis", Email = "sarah.davis@example.com", Phone = "+1-555-0104" },
                new Customer { CustomerID = 5, Name = "Robert Wilson", Email = "r.wilson@example.com", Phone = "+1-555-0105" }
            );

            // Seed Orders
            modelBuilder.Entity<Order>().HasData(
                new Order { OrderID = 1, Order_type = "Purchase", customerID = 1 },
                new Order { OrderID = 2, Order_type = "Service", customerID = 1 },
                new Order { OrderID = 3, Order_type = "Purchase", customerID = 2 },
                new Order { OrderID = 4, Order_type = "Rental", customerID = 3 },
                new Order { OrderID = 5, Order_type = "Purchase", customerID = 3 },
                new Order { OrderID = 6, Order_type = "Service", customerID = 4 }
            );
        }
    }
}
