using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InventoryManagement.Models;

namespace InventoryManagement.Controllers
{
    public class DatabaseController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DatabaseController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.Products = await _context.Products.ToListAsync();
            ViewBag.ProductTypes = await _context.ProductTypes.ToListAsync();
            ViewBag.Customers = await _context.Customers.Include(c => c.Orders).ToListAsync();
            ViewBag.Orders = await _context.Orders.Include(o => o.Customer).ToListAsync();

            return View();
        }

        public async Task<IActionResult> AddTestData()
        {
            // Add more products
            var newProducts = new List<Product>
            {
                new Product { Name = "Mechanical Keyboard", Type = "electronics", Amount = 30, Color = "RGB", Description = "Gaming mechanical keyboard with RGB lighting" },
                new Product { Name = "USB-C Cable", Type = "electronics", Amount = 100, Color = "White", Description = "3-meter USB-C charging cable" },
                new Product { Name = "Stapler", Type = "office suppliers", Amount = 45, Color = "Red", Description = "Heavy-duty office stapler" },
                new Product { Name = "Notebook A5", Type = "office suppliers", Amount = 150, Color = "Blue", Description = "Ruled notebook, 200 pages" },
                new Product { Name = "Air Filter", Type = "car parts", Amount = 20, Color = "White", Description = "Engine air filter for sedan cars" },
                new Product { Name = "Headphones", Type = "electronics", Amount = 25, Color = "Black", Description = "Noise-cancelling wireless headphones" }
            };
            _context.Products.AddRange(newProducts);

            // Add more customers
            var newCustomers = new List<Customer>
            {
                new Customer { Name = "David Miller", Email = "d.miller@example.com", Phone = "+1-555-0106" },
                new Customer { Name = "Lisa Anderson", Email = "lisa.a@example.com", Phone = "+1-555-0107" },
                new Customer { Name = "James Taylor", Email = "j.taylor@example.com", Phone = "+1-555-0108" }
            };
            _context.Customers.AddRange(newCustomers);

            await _context.SaveChangesAsync();

            // Add orders for new customers
            var david = await _context.Customers.FirstOrDefaultAsync(c => c.Email == "d.miller@example.com");
            var lisa = await _context.Customers.FirstOrDefaultAsync(c => c.Email == "lisa.a@example.com");

            if (david != null && lisa != null)
            {
                var newOrders = new List<Order>
                {
                    new Order { Order_type = "Purchase", customerID = david.CustomerID },
                    new Order { Order_type = "Rental", customerID = lisa.CustomerID },
                    new Order { Order_type = "Service", customerID = lisa.CustomerID }
                };
                _context.Orders.AddRange(newOrders);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }
    }
}
