using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using webshop.Data;
using webshop.Models;
using webshop.ViewModels;
using static System.Net.Mime.MediaTypeNames;

namespace webshop.Controllers
{
   
    public class AdminController : Controller
    {
        // ---------------- Dashboard ----------------

        private readonly WebshopDbContext _context;

        public AdminController(WebshopDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View();
        }

        // ---------------- Products ----------------
        public IActionResult Products()
        {
            ProductOverviewViewModel vm = new ProductOverviewViewModel()
            {
                Products = _context.Products.ToList()
            };

            return View(vm);
        }

       
        public IActionResult CreateProduct()
        {
            return View();
        }

      
        public IActionResult EditProduct(int id)
        {
            var product = new Product { Id = id, Name = "Dummy Product", Description = "Dummy description", Price = 9.99M, Rating = 4.0 };
            return View(product);
        }

      
        public IActionResult DeleteProduct(int id)
        {
            var product = new Product { Id = id, Name = "Dummy Product", Description = "Dummy description", Price = 9.99M, Rating = 4.0 };
            return View(product);
        }

      
        public IActionResult DetailsProduct(int id)
        {
            var product = new Product
            {
                Id = id,
                Name = "Protein Powder",
                Description = "High quality whey protein",
                Price = 29.99M,
                Rating = 4.5,
                ImageUrl = "/images/protein.jpg",
                NutritionFacts = new List<NutritionFact>
                {
                    new NutritionFact { Name = "Protein", Value = "24g" },
                    new NutritionFact { Name = "Calories", Value = "120 kcal" }
                }
            };
            return View(product);
        }

        // ---------------- Categories ----------------

        public IActionResult Categories()
        {
            CategoryOverviewViewModel vm = new CategoryOverviewViewModel()
            {
                Categories = _context.Categories.ToList()
            };

            return View(vm);
        }

        [HttpGet]
        public IActionResult CreateCategory()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCategory(CreateCategoryViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                _context.Add(new Category()
                {
                    Name = viewModel.Name
                });
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Categories));
            }
            return View(viewModel);
        }

        public IActionResult EditCategory(int id)
        {
            var category = new Category { Id = id, Name = "Dummy Category" };
            return View(category);
        }

        public IActionResult DeleteCategory(int id)
        {
            var category = new Category { Id = id, Name = "Dummy Category" };
            return View(category);
        }

        // ---------------- Orders ----------------
       
        public IActionResult Orders()
        {
            OrderOverviewViewModel vm = new OrderOverviewViewModel()
            {
                Orders = _context.Orders.ToList()
            };

            return View(vm);
        
        }

       
        public IActionResult OrderDetails(int id)
        {
            var order = new Order
            {
                Id = id,
                UserId = "user1",
                OrderDate = DateTime.Now.AddDays(-2),
                ShippingAddress = "123 Street, City",
                Status = "Pending",
                Items = new List<OrderItem>
                {
                    new OrderItem { Id = 1, ProductName = "Protein Powder", Price = 29.99M, Quantity = 1 },
                    new OrderItem { Id = 2, ProductName = "Creatine", Price = 19.99M, Quantity = 2 }
                }
            };

            return View(order);
        }
        // ---------------- Orders CRUD ----------------
        public IActionResult CreateOrder()
        {
            var dummyOrder = new Order
            {
                Id = 0,
                UserId = "",
                ShippingAddress = "",
                Status = "Pending",
                Items = new List<OrderItem>
        {
            new OrderItem(),
            new OrderItem()
        }
            };
            return View(dummyOrder);
        }

        public IActionResult EditOrder(int id)
        {
            var order = new Order
            {
                Id = id,
                UserId = "user1",
                ShippingAddress = "123 Street, City",
                Status = "Pending",
                Items = new List<OrderItem>
        {
            new OrderItem { Id = 1, ProductName = "Protein Powder", Price = 29.99M, Quantity = 1 },
            new OrderItem { Id = 2, ProductName = "Creatine", Price = 19.99M, Quantity = 2 }
        }
            };
            return View(order);
        }

        public IActionResult DeleteOrder(int id)
        {
            var order = new Order
            {
                Id = id,
                UserId = "user1",
                ShippingAddress = "123 Street, City",
                Status = "Pending",
                Items = new List<OrderItem>
        {
            new OrderItem { Id = 1, ProductName = "Protein Powder", Price = 29.99M, Quantity = 1 },
            new OrderItem { Id = 2, ProductName = "Creatine", Price = 19.99M, Quantity = 2 }
        }
            };
            return View(order);
        }

    }
}
