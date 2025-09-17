using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace webshop.ViewModels
{
    public class DeleteProductViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string? ImageUrl { get; set; }
        public int? CategoryId { get; set; }
        public string? CategoryName { get; set; }
        public int Stock { get; set; }

        // Voor consistency, optioneel: lijst van categorieën (alleen nodig als je dropdown wil tonen bij delete)
        public List<SelectListItem>? Categories { get; set; }
    }
}
