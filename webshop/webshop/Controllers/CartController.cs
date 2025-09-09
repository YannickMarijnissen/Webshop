using Microsoft.AspNetCore.Mvc;
using webshop.Models;
using System.Collections.Generic;

namespace webshop.Controllers
{
    public class CartController : Controller
    {
        private static readonly ShoppingCart _dummyCart = new ShoppingCart
        {
            Items = new List<ShoppingCartItem>
            {
                new ShoppingCartItem { Id = 1, Name = "Whey Protein", Price = 29.99m, Quantity = 2, ImageUrl="https://via.placeholder.com/100x100" },
                new ShoppingCartItem { Id = 2, Name = "Creatine", Price = 19.99m, Quantity = 1, ImageUrl="https://via.placeholder.com/100x100" }
            }
        };

        public IActionResult Index()
        {
            return View(_dummyCart);
        }

        [HttpPost]
        public IActionResult RemoveItem(int id)
        {
            var item = _dummyCart.Items.Find(i => i.Id == id);
            if (item != null)
            {
                _dummyCart.Items.Remove(item);
                TempData["Message"] = $"{item.Name} is verwijderd uit je winkelmandje.";
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult UpdateQuantity(int id, int quantity)
        {
            var item = _dummyCart.Items.Find(i => i.Id == id);
            if (item != null)
            {
                item.Quantity = quantity;
                TempData["Message"] = $"Aantal van {item.Name} is bijgewerkt.";
            }
            return RedirectToAction("Index");
        }
    }
}
