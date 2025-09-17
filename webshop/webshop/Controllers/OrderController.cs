using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using webshop.Data;
using webshop.ViewModels;

namespace webshop.Controllers
{
    public class OrderController : Controller
    {
        private readonly WebshopDbContext _context;

        public OrderController(WebshopDbContext context)
        {
            _context = context;
        }

        // Geschiedenis van orders
        public async Task<IActionResult> History()
        {
            var orders = await _context.Orders
                                       .Include(o => o.Items)
                                       .ThenInclude(i => i.Product)
                                       .OrderByDescending(o => o.OrderDate)
                                       .ToListAsync();

            var vm = new OrderHistoryViewModel
            {
                Orders = orders.Select(o => new OrderViewModel
                {
                    Id = o.Id,
                    OrderDate = o.OrderDate,
                    Items = o.Items.Select(i => new OrderItemViewModel
                    {
                        ProductName = i.Product.Name,
                        Price = i.Price,
                        Quantity = i.Quantity
                    }).ToList()
                }).ToList()
            };

            return View(vm);
        }

        // Details van een specifieke order
        public async Task<IActionResult> Details(int id)
        {
            var order = await _context.Orders
                                      .Include(o => o.Items)
                                      .ThenInclude(i => i.Product)
                                      .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null) return NotFound();

            var vm = new OrderViewModel
            {
                Id = order.Id,
                OrderDate = order.OrderDate,
                Items = order.Items.Select(i => new OrderItemViewModel
                {
                    ProductName = i.Product.Name,
                    Price = i.Price,
                    Quantity = i.Quantity
                }).ToList()
            };

            return View(vm);
        }
    }
}
