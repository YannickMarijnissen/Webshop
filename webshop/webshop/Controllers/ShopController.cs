using Microsoft.AspNetCore.Mvc;
using webshop.Models;
using System.Collections.Generic;

namespace webshop.Controllers
{
    public class ShopController : Controller
    {
        private static readonly List<Product> _dummyProducts = new List<Product>
        {
            new Product { Id = 1, Name = "Whey Protein", Price = 29.99m, Description = "High quality whey protein powder.", ImageUrl="https://via.placeholder.com/300x200", Rating=4.7 },
            new Product { Id = 2, Name = "Creatine", Price = 19.99m, Description = "Creatine monohydrate for strength and endurance.", ImageUrl="https://via.placeholder.com/300x200", Rating=4.6 },
            new Product { Id = 3, Name = "Pre-Workout", Price = 24.99m, Description = "Boost energy and focus before training.", ImageUrl="https://via.placeholder.com/300x200", Rating=4.4 }
        };

        public IActionResult Index()
        {
            return View(_dummyProducts);
        }

        [HttpPost]
        public IActionResult AddToCart(int id, int quantity)
        {
            var product = _dummyProducts.Find(p => p.Id == id);
            if (product == null) return NotFound();

            TempData["Message"] = $"{quantity}x {product.Name} toegevoegd aan je winkelmandje!";
            return RedirectToAction("Index");
        }
    }
}
