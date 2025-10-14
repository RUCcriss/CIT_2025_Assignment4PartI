using System;
using System.IO;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using static Assignment4.DataService;

namespace Assignment4;
public class NorthwindContext : DbContext
{
    public DbSet<Category> Categories { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderDetail> OrderDetails { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.LogTo(Console.WriteLine, Microsoft.Extensions.Logging.LogLevel.Information);
        optionsBuilder.EnableSensitiveDataLogging();
        var json = File.ReadAllText("dbconfig.json");
        var cfg = JsonSerializer.Deserialize<DbConfig>(json)!;
        var conn = $"Host={cfg.Host};Database={cfg.Database};Username={cfg.User};Password={cfg.Password}";
        optionsBuilder.UseNpgsql(conn);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Category configuration
        modelBuilder.Entity<Category>().ToTable("categories");
        modelBuilder.Entity<Category>().HasKey(c => c.Id);
        modelBuilder.Entity<Category>().Property(c => c.Id).HasColumnName("categoryid");
        modelBuilder.Entity<Category>().Property(c => c.Name).HasColumnName("categoryname").HasMaxLength(15).IsRequired();
        modelBuilder.Entity<Category>().Property(c => c.Description).HasColumnName("description").HasMaxLength(300);

        // Product configuration
        modelBuilder.Entity<Product>().ToTable("products");
        modelBuilder.Entity<Product>().HasKey(p => p.Id);
        modelBuilder.Entity<Product>().Property(p => p.Id).HasColumnName("productid");
        modelBuilder.Entity<Product>().Property(p => p.Name).HasColumnName("productname").HasMaxLength(40).IsRequired();
        modelBuilder.Entity<Product>().Property(p => p.SupplierId).HasColumnName("supplierid");
        modelBuilder.Entity<Product>().Property(p => p.CategoryId).HasColumnName("categoryid");
        modelBuilder.Entity<Product>().Property(p => p.QuantityPerUnit).HasColumnName("quantityperunit").HasMaxLength(20);
        modelBuilder.Entity<Product>().Property(p => p.UnitPrice).HasColumnName("unitprice");
        modelBuilder.Entity<Product>().Property(p => p.UnitsInStock).HasColumnName("unitsinstock");

        // Product relationships
        modelBuilder.Entity<Product>()
            .HasOne(p => p.Category)
            .WithMany()
            .HasForeignKey(p => p.CategoryId)
            .HasConstraintName("fk_product_category")
            .OnDelete(DeleteBehavior.Restrict);

        // Order configuration
        modelBuilder.Entity<Order>().ToTable("orders");
        modelBuilder.Entity<Order>().HasKey(o => o.Id);
        modelBuilder.Entity<Order>().Property(o => o.Id).HasColumnName("orderid");
        modelBuilder.Entity<Order>().Property(o => o.CustomerId).HasColumnName("customerid").HasMaxLength(5);
        modelBuilder.Entity<Order>().Property(o => o.EmployeeId).HasColumnName("employeeid");
        modelBuilder.Entity<Order>().Property(o => o.Date).HasColumnName("orderdate");
        modelBuilder.Entity<Order>().Property(o => o.Required).HasColumnName("requireddate");
        modelBuilder.Entity<Order>().Property(o => o.ShippedDate).HasColumnName("shippeddate");
        modelBuilder.Entity<Order>().Property(o => o.Freight).HasColumnName("freight");
        modelBuilder.Entity<Order>().Property(o => o.ShipName).HasColumnName("shipname").HasMaxLength(40);
        modelBuilder.Entity<Order>().Property(o => o.ShipAddress).HasColumnName("shipaddress").HasMaxLength(60);
        modelBuilder.Entity<Order>().Property(o => o.ShipCity).HasColumnName("shipcity").HasMaxLength(15);
        modelBuilder.Entity<Order>().Property(o => o.ShipPostalCode).HasColumnName("shippostalcode").HasMaxLength(10);
        modelBuilder.Entity<Order>().Property(o => o.ShipCountry).HasColumnName("shipcountry").HasMaxLength(15);

        // OrderDetail configuration
        modelBuilder.Entity<OrderDetail>().ToTable("orderdetails");
        modelBuilder.Entity<OrderDetail>().HasKey(od => new { od.OrderId, od.ProductId });
        modelBuilder.Entity<OrderDetail>().Property(od => od.OrderId).HasColumnName("orderid");
        modelBuilder.Entity<OrderDetail>().Property(od => od.ProductId).HasColumnName("productid");
        modelBuilder.Entity<OrderDetail>().Property(od => od.UnitPrice).HasColumnName("unitprice");
        modelBuilder.Entity<OrderDetail>().Property(od => od.Quantity).HasColumnName("quantity");
        modelBuilder.Entity<OrderDetail>().Property(od => od.Discount).HasColumnName("discount");

        // OrderDetail relationships
        modelBuilder.Entity<OrderDetail>()
            .HasOne(od => od.Order)
            .WithMany(o => o.OrderDetails)
            .HasForeignKey(od => od.OrderId)
            .HasConstraintName("fk_orderdetail_order")
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<OrderDetail>()
            .HasOne(od => od.Product)
            .WithMany()
            .HasForeignKey(od => od.ProductId)
            .HasConstraintName("fk_orderdetail_product")
            .OnDelete(DeleteBehavior.Restrict);
    }

    private record DbConfig(string Host, string Database, string User, string Password);
}
