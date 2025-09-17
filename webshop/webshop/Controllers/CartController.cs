using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using webshop.Models;
using webshop.ViewModels;

public class CartController : Controller
{
    // Winkelmandje pagina
    public IActionResult Index()
    {
        var cartJson = HttpContext.Session.GetString("Cart");
        var cartItems = string.IsNullOrEmpty(cartJson)
            ? new List<ShoppingCartItem>()
            : JsonSerializer.Deserialize<List<ShoppingCartItem>>(cartJson)!;

        var vm = new ShoppingCartViewModel
        {
            Items = cartItems.Select(c => new ShoppingCartItemViewModel
            {
                ProductId = c.ProductId,
                Name = c.Name,
                Price = c.Price,
                Quantity = c.Quantity,
                ImageUrl = c.ImageUrl
            }).ToList()
        };

        return View(vm);
    }

    // Item verwijderen
    [HttpPost]
    public IActionResult RemoveItem(int id)
    {
        var cartJson = HttpContext.Session.GetString("Cart");
        var cart = string.IsNullOrEmpty(cartJson)
            ? new List<ShoppingCartItem>()
            : JsonSerializer.Deserialize<List<ShoppingCartItem>>(cartJson)!;

        var item = cart.FirstOrDefault(c => c.ProductId == id);
        if (item != null)
        {
            cart.Remove(item);
            HttpContext.Session.SetString("Cart", JsonSerializer.Serialize(cart));
        }

        TempData["Message"] = "Item verwijderd!";
        return RedirectToAction("Index");
    }

    // Aantal bijwerken
    [HttpPost]
    public IActionResult UpdateQuantity(int id, int quantity)
    {
        var cartJson = HttpContext.Session.GetString("Cart");
        var cart = string.IsNullOrEmpty(cartJson)
            ? new List<ShoppingCartItem>()
            : JsonSerializer.Deserialize<List<ShoppingCartItem>>(cartJson)!;

        var item = cart.FirstOrDefault(c => c.ProductId == id);
        if (item != null)
        {
            item.Quantity = quantity;
            HttpContext.Session.SetString("Cart", JsonSerializer.Serialize(cart));
        }

        return RedirectToAction("Index");
    }
}
