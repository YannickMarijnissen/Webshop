using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using webshop.Data;
using webshop.ViewModels;

namespace webshop.Controllers
{
    public class HomeController : Controller
    {
        private readonly WebshopDbContext _context;

        public HomeController(WebshopDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var vm = new ProductOverviewViewModel
            {
                // Haal enkel de eerste 3 producten op, bijv. nieuwste
                Products = await _context.Products
                                         .OrderByDescending(p => p.Id)
                                         .Take(3)
                                         .ToListAsync()
            };

            return View(vm);
        }
    }
}
