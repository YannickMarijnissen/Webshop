using Microsoft.AspNetCore.Mvc;
using webshop.Models;

namespace webshop.Controllers
{
    public class CheckoutController : Controller
    {
        // GET: Checkout/Index
        public IActionResult Index()
        {
            return View();
        }

        // POST: Checkout/Index
        [HttpPost]
        public IActionResult Index(CheckoutFormModel form)
        {
            if (!ModelState.IsValid)
            {
                return View(form);
            }

            // Hier zou normaal betaling/validatie plaatsvinden
            TempData["CustomerName"] = form.FullName;
            return RedirectToAction("Confirmation");
        }

        public IActionResult Confirmation()
        {
            ViewBag.CustomerName = TempData["CustomerName"];
            return View();
        }
    }
}
