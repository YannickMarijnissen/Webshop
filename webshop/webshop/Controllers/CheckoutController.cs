using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using webshop.Data;
using webshop.Models;
using System.Text.Json;

public class CheckoutController : Controller
{
    private readonly WebshopDbContext _context;
    private readonly UserManager<User> _userManager;

    public CheckoutController(WebshopDbContext context, UserManager<User> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // GET: Checkout
    public IActionResult Index()
    {
        var form = new CheckoutFormModel();

        // Als gebruiker ingelogd is, vul automatisch opgeslagen adresgegevens in
        if (User.Identity!.IsAuthenticated)
        {
            var userId = _userManager.GetUserId(User);
            var user = _context.Users.FirstOrDefault(u => u.Id == userId);
            if (user != null)
            {
                form.FullName = $"{user.Voornaam} {user.Naam}";
                form.Email = user.Email!;
                form.Address = user.Straat;
                form.City = user.Gemeente;
                form.PostalCode = user.Postcode?.ToString();
            }
        }

        return View(form);
    }

    // POST: Checkout
    [HttpPost]
    public async Task<IActionResult> Index(CheckoutFormModel form)
    {
        if (!ModelState.IsValid)
        {
            return View(form);
        }

        // 1. Order aanmaken
        var userId = User.Identity!.IsAuthenticated ? _userManager.GetUserId(User) : null;

        var order = new Order
        {
            UserId = userId ?? "Guest",
            OrderDate = DateTime.Now,
            Status = "Pending",
            ShippingAddress = form.Address
        };
        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        // 2. OrderItems toevoegen
        var cartJson = HttpContext.Session.GetString("Cart");
        var cartItems = string.IsNullOrEmpty(cartJson)
            ? new List<ShoppingCartItem>()
            : JsonSerializer.Deserialize<List<ShoppingCartItem>>(cartJson)!;

        foreach (var item in cartItems)
        {
            _context.OrderItems.Add(new OrderItem
            {
                OrderId = order.Id,
                ProductId = item.ProductId,
                Quantity = item.Quantity,
                Price = item.Price
            });
        }
        await _context.SaveChangesAsync();

        // 3. Winkelmand legen
        HttpContext.Session.Remove("Cart");

        // 4. Eventueel user adres opslaan voor volgende keer
        if (User.Identity!.IsAuthenticated)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user != null)
            {
                user.Straat = form.Address;
                user.Gemeente = form.City;
                if (int.TryParse(form.PostalCode, out var postcode))
                    user.Postcode = postcode;

                await _userManager.UpdateAsync(user);
            }
        }

        TempData["CustomerName"] = form.FullName;
        return RedirectToAction("Confirmation");
    }

    public IActionResult Confirmation()
    {
        ViewBag.CustomerName = TempData["CustomerName"];
        return View();
    }
}
