using Microsoft.AspNetCore.Mvc.Rendering;
using webshop.Models;

namespace webshop.ViewModels
{
    public class ShopViewModel
    {
        public List<Product> Products { get; set; } = new List<Product>();

        // Filters
        public string? SearchQuery { get; set; }
        public int? CategoryId { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }

        public List<SelectListItem> Categories { get; set; } = new List<SelectListItem>();

        // Paginatie
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
    }
}
