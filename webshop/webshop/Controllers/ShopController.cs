using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using webshop.Data;
using webshop.Models;
using webshop.ViewModels;


public class ShopController : Controller
{
    private readonly WebshopDbContext _context;
    private const int PageSize = 9;

    public ShopController(WebshopDbContext context)
    {
        _context = context;
    }

    // SHOP INDEX
    public IActionResult Index(string? searchQuery, int? categoryId, decimal? minPrice, decimal? maxPrice, int page = 1)
    {
        var query = _context.Products.Include(p => p.Category).AsQueryable();

        if (!string.IsNullOrEmpty(searchQuery))
            query = query.Where(p => p.Name.Contains(searchQuery) || p.Description.Contains(searchQuery));

        if (categoryId.HasValue)
            query = query.Where(p => p.CategoryId == categoryId.Value);

        if (minPrice.HasValue)
            query = query.Where(p => p.Price >= minPrice.Value);

        if (maxPrice.HasValue)
            query = query.Where(p => p.Price <= maxPrice.Value);

        var totalProducts = query.Count();
        var products = query
            .OrderBy(p => p.Name)
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .ToList();

        var vm = new ShopViewModel
        {
            Products = products,
            SearchQuery = searchQuery,
            CategoryId = categoryId,
            MinPrice = minPrice,
            MaxPrice = maxPrice,
            Categories = _context.Categories
                .Select(c => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Name
                }).ToList(),
            CurrentPage = page,
            TotalPages = (int)Math.Ceiling(totalProducts / (double)PageSize)
        };

        return View(vm);
    }

    public IActionResult Details(int id)
    {
        var product = _context.Products.FirstOrDefault(p => p.Id == id);
        if (product == null) return NotFound();

        var vm = new ProductCartViewModel
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            ImageUrl = product.ImageUrl,
            CartMessage = TempData["CartMessage"] as string
        };

        return View(vm);
    }

    [HttpPost]
    public IActionResult AddToCart(int ProductId, int Quantity)
    {
        var product = _context.Products.FirstOrDefault(p => p.Id == ProductId);
        if (product == null) return NotFound();

        var cartJson = HttpContext.Session.GetString("Cart");
        var cart = string.IsNullOrEmpty(cartJson)
            ? new List<ShoppingCartItem>()
            : JsonSerializer.Deserialize<List<ShoppingCartItem>>(cartJson)!;

        var existingItem = cart.FirstOrDefault(c => c.ProductId == product.Id);
        if (existingItem != null)
            existingItem.Quantity += Quantity;
        else
            cart.Add(new ShoppingCartItem
            {
                ProductId = product.Id,
                Name = product.Name,
                Price = product.Price,
                Quantity = Quantity,
                ImageUrl = product.ImageUrl
            });

        HttpContext.Session.SetString("Cart", JsonSerializer.Serialize(cart));

        TempData["CartMessage"] = $"{Quantity} × {product.Name} toegevoegd aan je winkelmandje!";

        return RedirectToAction("Details", new { id = ProductId });
    }


}
