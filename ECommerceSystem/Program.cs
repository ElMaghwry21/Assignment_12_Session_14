using ECommerceSystem.Data;
using ECommerceSystem.Entities;
using Microsoft.EntityFrameworkCore;

namespace ECommerceSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== E-Commerce System (EF Core Code-First) ===\n");

            using var db = new AppDbContext();

            // Create the database and apply migrations
            db.Database.EnsureDeleted();
            db.Database.EnsureCreated();
            Console.WriteLine("Database created successfully.\n");

            SeedData(db);
            ShowData(db);
        }

        static void SeedData(AppDbContext db)
        {
            // Categories
            var electronics = new Category { Name = "Electronics" };
            var books = new Category { Name = "Books" };
            db.Categories.AddRange(electronics, books);
            db.SaveChanges();

            // Products (each belongs to a category -> Many-to-One)
            var laptop = new Product { Name = "Laptop", Price = 1200, Category = electronics };
            var phone = new Product { Name = "Smart Phone", Price = 800, Category = electronics };
            var novel = new Product { Name = "C# in Depth", Price = 45, Category = books };
            db.Products.AddRange(laptop, phone, novel);
            db.SaveChanges();

            // Customer
            var customer = new Customer { Name = "Ahmed Ali", Email = "ahmed@example.com" };
            db.Customers.Add(customer);
            db.SaveChanges();

            // Order belonging to a customer -> One-to-Many (Customer -> Order)
            var order = new Order { OrderDate = DateTime.Now, Customer = customer };

            // Order contains products through OrderDetail -> Many-to-Many (Order <-> Product)
            order.OrderDetails = new List<OrderDetail>
            {
                new OrderDetail { Product = laptop, Quantity = 1 },
                new OrderDetail { Product = novel, Quantity = 2 }
            };
            db.Orders.Add(order);
            db.SaveChanges();

            Console.WriteLine("Seed data inserted.\n");
        }

        static void ShowData(AppDbContext db)
        {
            Console.WriteLine("--- Categories and their Products (One-to-Many) ---");
            var categories = db.Categories.Include(c => c.Products).ToList();
            foreach (var cat in categories)
            {
                Console.WriteLine($"Category [{cat.Id}] {cat.Name}");
                foreach (var p in cat.Products)
                    Console.WriteLine($"   - Product [{p.Id}] {p.Name}, Price = {p.Price:C}");
            }

            Console.WriteLine("\n--- Customer and their Orders (One-to-Many) ---");
            var customer = db.Customers
                .Include(c => c.Orders)
                .ThenInclude(o => o.OrderDetails)
                .ThenInclude(od => od.Product)
                .First();

            Console.WriteLine($"Customer [{customer.Id}] {customer.Name} ({customer.Email})");
            foreach (var o in customer.Orders)
            {
                Console.WriteLine($"   Order [{o.Id}] Date: {o.OrderDate:d}");
                foreach (var od in o.OrderDetails)
                    Console.WriteLine($"      - {od.Product.Name} x {od.Quantity} = {od.Product.Price * od.Quantity:C}");
            }
        }
    }
}
