using Microsoft.AspNetCore.Identity;
using webshop.Models;

namespace webshop.Data
{
    public static class DbInitializer
    {
        public static async Task InitializeAsync(WebshopDbContext context, UserManager<User> userManager, RoleManager<IdentityRole> roleManager)
        {
            // Zorg dat de DB bestaat
            context.Database.EnsureCreated();

            // --- Roles aanmaken ---
            if (!await roleManager.RoleExistsAsync("Admin"))
            {
                await roleManager.CreateAsync(new IdentityRole("Admin"));
            }

            if (!await roleManager.RoleExistsAsync("User"))
            {
                await roleManager.CreateAsync(new IdentityRole("User"));
            }

            // --- Admin user aanmaken ---
            var adminEmail = "admin@gymfit.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new User
                {
                    UserName = "admin",
                    Email = adminEmail,
                    EmailConfirmed = true
                };
                await userManager.CreateAsync(adminUser, "Admin123!"); // Sterk wachtwoord
                await userManager.AddToRoleAsync(adminUser, "Admin");
            }

            // --- Check of er al categories zijn ---
            if (context.Categories.Any())
            {
                return; // DB is al gevuld
            }

            // --- Categorieën ---
            var categories = new Category[]
            {
                new Category { Name = "T-Shirts" },
                new Category { Name = "Shorts" },
                new Category { Name = "Leggings" },
                new Category { Name = "Hoodies" }
            };
            context.Categories.AddRange(categories);
            context.SaveChanges();

            // --- Producten ---
            var products = new Product[]
            {
                new Product {
                    Name = "Power T-Shirt",
                    Description = "POWER. TIME TO WORK. Power’s timeless, tireless design...",
                    Price = 35,
                    Stock = 50,
                    ImageUrl = "Power T-shirt.png",
                    CategoryId = categories.First(c => c.Name == "T-Shirts").Id
                },
                new Product {
                    Name = "Gym Hoodie",
                    Description = "Comfortable hoodie for workouts and leisure",
                    Price = 60,
                    Stock = 30,
                    ImageUrl = "Gym Hoodie.png",
                    CategoryId = categories.First(c => c.Name == "Hoodies").Id
                },
                new Product {
                    Name = "Pro Shorts",
                    Description = "Breathable shorts for optimal performance",
                    Price = 25,
                    Stock = 40,
                    ImageUrl = "Pro Shorts.png",
                    CategoryId = categories.First(c => c.Name == "Shorts").Id
                },
                new Product {
                    Name = "Flex Leggings",
                    Description = "Stretchy leggings for all types of training",
                    Price = 45,
                    Stock = 35,
                    ImageUrl = "Flex Leggings.png",
                    CategoryId = categories.First(c => c.Name == "Leggings").Id
                }
            };
            context.Products.AddRange(products);
            context.SaveChanges();

            // --- Orders ---
            var orders = new Order[]
            {
                new Order
                {
                    UserId = adminUser.Id,
                    OrderDate = DateTime.Now.AddDays(-5),
                    ShippingAddress = "123 Fitness Street, Amsterdam",
                    Status = "Delivered",
                    Items = new List<OrderItem>
                    {
                        new OrderItem { ProductId = products[0].Id, Quantity = 2, Price = products[0].Price },
                        new OrderItem { ProductId = products[2].Id, Quantity = 1, Price = products[2].Price }
                    }
                }
            };
            context.Orders.AddRange(orders);
            context.SaveChanges();
        }
    }
}
