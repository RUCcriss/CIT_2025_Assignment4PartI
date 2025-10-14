using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace Assignment4
{

    public class DataService
    {
        public List<Category> GetCategories()
        {
            var db = new NorthwindContext();
            return db.Categories
                     .OrderBy(c => c.Id)
                     .ToList();
        }

        //GetCategory takes an int and returns a Category object
        public Category GetCategory(int id)
        {
            var db = new NorthwindContext();
            return db.Categories
                     .Where(c => c.Id == id)
                     .FirstOrDefault();
        }

        public Category CreateCategory(string name, string description)
        {
            var db = new NorthwindContext();
            var nextId = db.Categories.Any() ? db.Categories.Max(c => c.Id) + 1 : 1;

            var category = new Category
            {
                Id = nextId,
                Name = name,
                Description = description
            };
            db.Categories.Add(category);
            db.SaveChanges();
            return category;
        }

        public bool DeleteCategory(int id)
        {
            var db = new NorthwindContext();
            var category = db.Categories
                             .Where(c => c.Id == id)
                             .FirstOrDefault();
            if (category == null)
            {
                return false;
            }
            db.Categories.Remove(category);
            db.SaveChanges();
            return true;
        }

        public bool UpdateCategory(int id, string name, string description)
        {
            var db = new NorthwindContext();
            var category = db.Categories
                             .Where(c => c.Id == id)
                             .FirstOrDefault();
            if (category == null)
            {
                return false;
            }
            category.Name = name;
            category.Description = description;
            db.SaveChanges();
            return true;
        }

        public List<Product> GetProducts()
        {
            var db = new NorthwindContext();
            var products = db.Products
                             .Include(p => p.Category)
                             .OrderBy(p => p.Id)
                             .ToList();

            foreach (var p in products)
                p.CategoryName = p.Category?.Name;

            return products;
        }

        public Product GetProduct(int id)
        {
            var db = new NorthwindContext();
            var product = db.Products
                            .Include(p => p.Category)
                            .Where(p => p.Id == id)
                            .FirstOrDefault();

            if (product != null)
                product.CategoryName = product.Category?.Name;

            return product;
        }


        public List<Product> GetProductByCategory(int categoryId)
        {
            var db = new NorthwindContext();
            var products = db.Products
                             .Include(p => p.Category)
                             .Where(p => p.CategoryId == categoryId)
                             .OrderBy(p => p.Id)
                             .ToList();

            foreach (var p in products)
                p.CategoryName = p.Category?.Name;

            return products;
        }

        public List<Product> GetProductByName(string nameSubstring)
        {
            var db = new NorthwindContext();
            var products = db.Products
                             .Include(p => p.Category)
                             .Where(p => p.Name.ToLower().Contains(nameSubstring.ToLower()))
                             .OrderBy(p => p.Id)
                             .ToList();

            foreach (var p in products)
                p.CategoryName = p.Category?.Name;

            return products;
        }

    }

    public class Order
    {
        public int Id { get; set; }
        public string CustomerId { get; set; }
        public int? EmployeeId { get; set; }
        public DateTime Date { get; set; }
        public DateTime Required { get; set; }
        public DateTime? ShippedDate { get; set; }
        public int Freight { get; set; }
        public string ShipName { get; set; }
        public string ShipAddress { get; set; }
        public string ShipCity { get; set; }
        public string ShipPostalCode { get; set; }
        public string ShipCountry { get; set; }

        public ICollection<OrderDetail> OrderDetails { get; set; }
    }

    public class OrderDetail
    {
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal Discount { get; set; }

        public Order Order { get; set; }
        public Product Product { get; set; }
    }

    public class Product
    {

        public int Id { get; set; }
        public string Name { get; set; }
        public int? SupplierId { get; set; }
        public int? CategoryId { get; set; }
        public string QuantityPerUnit { get; set; }
        public double UnitPrice { get; set; }
        public int UnitsInStock { get; set; }

        public Category Category { get; set; }
        [NotMapped]
        public string CategoryName { get; set; }
        [NotMapped]
        public string ProductName => Name;
    }

    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }
}
