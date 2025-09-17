using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using webshop.Data;
using webshop.Models;
using webshop.ViewModels;

namespace webshop.Controllers
{
    public class AdminController : Controller
    {
        private readonly WebshopDbContext _context;
        private readonly IWebHostEnvironment _environment;
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;


        public AdminController(WebshopDbContext context, IWebHostEnvironment environment,UserManager<User> userManager, RoleManager<IdentityRole> roleManager)
        {
            _context = context;
            _environment = environment;
            _userManager = userManager;
            _roleManager = roleManager;

        }

        public IActionResult Index() => View();

        // ---------------- Categories ----------------
        public IActionResult Categories()
        {
            var vm = new CategoryOverviewViewModel
            {
                Categories = _context.Categories.ToList()
            };
            return View(vm);
        }

        [HttpGet]
        public IActionResult CreateCategory() => View(new CreateCategoryViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCategory(CreateCategoryViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var category = new Category { Name = vm.Name };
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Categories));
        }

        // ---------------- Products ----------------
        public IActionResult Products()
        {
            var vm = new ProductOverviewViewModel
            {
                Products = _context.Products.Include(p => p.Category).ToList()
            };
            return View(vm);
        }

        [HttpGet]
        public IActionResult DetailsProduct(int id)
        {
            var product = _context.Products
                                  .Include(p => p.Category)
                                  .FirstOrDefault(p => p.Id == id);

            if (product == null) return NotFound();

            var vm = new ProductDetailsViewModel
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                Stock = product.Stock,
                ImageUrl = product.ImageUrl,
                CategoryName = product.Category?.Name
            };

            return View(vm);
        }

        [HttpGet]
        public IActionResult CreateProduct()
        {
            ViewBag.Categories = _context.Categories
                .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
                .ToList();

            return View(new CreateProductViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateProduct(CreateProductViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = _context.Categories
                    .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
                    .ToList();
                return View(vm);
            }

            string imageUrl = null;
            if (vm.ImageUrl != null)
            {
                var uploadsPath = Path.Combine(_environment.WebRootPath, "images");

                if (!Directory.Exists(uploadsPath))
                {
                    Directory.CreateDirectory(uploadsPath);
                }

                var fileName = Guid.NewGuid() + Path.GetExtension(vm.ImageUrl.FileName);
                var filePath = Path.Combine(uploadsPath, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await vm.ImageUrl.CopyToAsync(stream);
                }

                imageUrl = "/images/" + fileName;
            }

            var product = new Product
            {
                Name = vm.Name,
                Description = vm.Description,
                Price = vm.Price,
                Stock = vm.Stock,
                ImageUrl = imageUrl,
                CategoryId = vm.CategoryId
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Products));
        }

        [HttpGet]
        public IActionResult EditProduct(int id)
        {
            var product = _context.Products.Find(id);
            if (product == null) return NotFound();

            var vm = new EditProductViewModel
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                Stock = product.Stock,
                CategoryId = product.CategoryId,
                Categories = _context.Categories
                    .Select(c => new SelectListItem
                    {
                        Value = c.Id.ToString(),
                        Text = c.Name
                    }).ToList()
            };

            ViewBag.CurrentImage = product.ImageUrl;

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProduct(EditProductViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                vm.Categories = _context.Categories
                    .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
                    .ToList();
                return View(vm);
            }

            var product = await _context.Products.FindAsync(vm.Id);
            if (product == null) return NotFound();

            product.Name = vm.Name;
            product.Description = vm.Description;
            product.Price = vm.Price;
            product.Stock = vm.Stock;
            product.CategoryId = vm.CategoryId;

            // Alleen als er echt een nieuw bestand is
            if (vm.ImageUrl != null && vm.ImageUrl.Length > 0)
            {
                var uploadsPath = Path.Combine(_environment.WebRootPath, "images");

                if (!Directory.Exists(uploadsPath))
                {
                    Directory.CreateDirectory(uploadsPath);
                }

                var fileName = Guid.NewGuid() + Path.GetExtension(vm.ImageUrl.FileName);
                var filePath = Path.Combine(uploadsPath, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await vm.ImageUrl.CopyToAsync(stream);
                }

                product.ImageUrl = "/images/" + fileName;
            }

            _context.Update(product);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Products));
        }

        [HttpGet]
        public IActionResult DeleteProduct(int id)
        {
            var product = _context.Products.Include(p => p.Category)
                                           .FirstOrDefault(p => p.Id == id);
            if (product == null) return NotFound();

            var vm = new DeleteProductViewModel
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                Stock = product.Stock,
                ImageUrl = product.ImageUrl,
                CategoryId = product.CategoryId,
                CategoryName = product.Category?.Name
            };

            return View(vm);
        }

        [HttpPost, ActionName("DeleteProduct")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteProductConfirmed(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Products));
        }

        // ---------------- Orders ----------------
        public IActionResult Orders()
        {
            var vm = new OrderOverviewViewModel
            {
                Orders = _context.Orders
                                 .Include(o => o.Items)
                                 .ThenInclude(oi => oi.Product)
                                 .ToList()
            };
            return View(vm);
        }

        [HttpGet]
        public IActionResult CreateOrder()
        {
            var vm = new CreateOrderViewModel
            {
                OrderDate = DateTime.Now,
                Products = _context.Products
                                   .Select(p => new SelectListItem { Value = p.Id.ToString(), Text = p.Name })
                                   .ToList()
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateOrder(CreateOrderViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                vm.Products = _context.Products
                    .Select(p => new SelectListItem { Value = p.Id.ToString(), Text = p.Name })
                    .ToList();
                return View(vm);
            }

            var order = new Order
            {
                UserId = vm.UserId,
                OrderDate = vm.OrderDate,
                Status = vm.Status,
                ShippingAddress = vm.ShippingAddress
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            // Voeg producten toe als OrderItems
            foreach (var pid in vm.ProductIds)
            {
                var product = await _context.Products.FindAsync(pid);
                if (product != null)
                {
                    _context.OrderItems.Add(new OrderItem
                    {
                        OrderId = order.Id,
                        ProductId = product.Id,
                        Quantity = 1,
                        Price = product.Price
                    });
                }
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Orders));
        }

        [HttpGet]
        public IActionResult EditOrder(int id)
        {
            var order = _context.Orders
                                .Include(o => o.Items)
                                .ThenInclude(oi => oi.Product)
                                .FirstOrDefault(o => o.Id == id);
            if (order == null) return NotFound();

            var vm = new EditOrderViewModel
            {
                Id = order.Id,
                UserId = order.UserId,
                OrderDate = order.OrderDate,
                Status = order.Status,
                ShippingAddress = order.ShippingAddress,
                ProductIds = order.Items.Select(i => i.ProductId).ToList(),
                Products = _context.Products
                                   .Select(p => new SelectListItem { Value = p.Id.ToString(), Text = p.Name })
                                   .ToList()
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditOrder(EditOrderViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                vm.Products = _context.Products
                    .Select(p => new SelectListItem { Value = p.Id.ToString(), Text = p.Name })
                    .ToList();
                return View(vm);
            }

            var order = await _context.Orders
                                      .Include(o => o.Items)
                                      .FirstOrDefaultAsync(o => o.Id == vm.Id);

            if (order == null) return NotFound();

            order.UserId = vm.UserId;
            order.OrderDate = vm.OrderDate;
            order.Status = vm.Status;
            order.ShippingAddress = vm.ShippingAddress;

            // Update OrderItems
            _context.OrderItems.RemoveRange(order.Items);

            foreach (var pid in vm.ProductIds)
            {
                var product = await _context.Products.FindAsync(pid);
                if (product != null)
                {
                    _context.OrderItems.Add(new OrderItem
                    {
                        OrderId = order.Id,
                        ProductId = product.Id,
                        Quantity = 1,
                        Price = product.Price
                    });
                }
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Orders));
        }

        [HttpGet]
        public IActionResult DeleteOrder(int id)
        {
            var order = _context.Orders.Find(id);
            if (order == null) return NotFound();

            var vm = new DeleteOrderViewModel
            {
                Id = order.Id,
                UserId = order.UserId,
                OrderDate = order.OrderDate,
                Status = order.Status
            };

            return View(vm);
        }

        [HttpPost, ActionName("DeleteOrder")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteOrderConfirmed(int id)
        {
            var order = await _context.Orders
                                      .Include(o => o.Items)
                                      .FirstOrDefaultAsync(o => o.Id == id);

            if (order != null)
            {
                _context.OrderItems.RemoveRange(order.Items);
                _context.Orders.Remove(order);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Orders));
        }

        [HttpGet]
        public IActionResult DetailsOrder(int id)
        {
            var order = _context.Orders
                                .Include(o => o.Items)
                                .ThenInclude(oi => oi.Product)
                                .FirstOrDefault(o => o.Id == id);

            if (order == null) return NotFound();

            var vm = new OrderDetailsViewModel
            {
                Id = order.Id,
                UserId = order.UserId,
                OrderDate = order.OrderDate,
                Status = order.Status,
                ShippingAddress = order.ShippingAddress,
                Total = order.Total,
                ProductNames = order.Items.Select(i => i.Product.Name).ToList()
            };

            return View(vm);
        }
        // ---------------- Users ----------------
        public async Task<IActionResult> Users()
        {
            // haal alle users op (async)
            var users = await _userManager.Users.ToListAsync();

            var vm = new UserOverviewViewModel();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                vm.Users.Add(new UserDetailsViewModel
                {
                    Id = user.Id,
                    Email = user.Email,
                    UserName = user.UserName,
                    Role = roles.Any() ? string.Join(", ", roles) : "Geen rol"
                });
            }

            return View(vm);
        }

        [HttpGet]
        public IActionResult CreateUser() => View(new CreateUserViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateUser(CreateUserViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var user = new User { UserName = vm.Email, Email = vm.Email };
            var result = await _userManager.CreateAsync(user, vm.Password);

            if (result.Succeeded)
            {
                if (!await _roleManager.RoleExistsAsync(vm.Role))
                {
                    await _roleManager.CreateAsync(new IdentityRole(vm.Role));
                }
                await _userManager.AddToRoleAsync(user, vm.Role);
                return RedirectToAction(nameof(Users));
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);

            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> EditUser(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            var roles = await _userManager.GetRolesAsync(user);

            var vm = new EditUserViewModel
            {
                Id = user.Id,
                Email = user.Email,
                Role = roles.FirstOrDefault() ?? "User"
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditUser(EditUserViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var user = await _userManager.FindByIdAsync(vm.Id);
            if (user == null) return NotFound();

            user.Email = vm.Email;
            user.UserName = vm.Email;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError("", error.Description);
                return View(vm);
            }

            var currentRoles = await _userManager.GetRolesAsync(user);
            await _userManager.RemoveFromRolesAsync(user, currentRoles);
            if (!await _roleManager.RoleExistsAsync(vm.Role))
            {
                await _roleManager.CreateAsync(new IdentityRole(vm.Role));
            }
            await _userManager.AddToRoleAsync(user, vm.Role);

            return RedirectToAction(nameof(Users));
        }

        [HttpGet]
        public async Task<IActionResult> DeleteUser(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            var vm = new DeleteUserViewModel
            {
                Id = user.Id,
                Email = user.Email
            };

            return View(vm);
        }

        [HttpPost, ActionName("DeleteUser")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteUserConfirmed(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user != null)
            {
                await _userManager.DeleteAsync(user);
            }
            return RedirectToAction(nameof(Users));
        }

    }
}
