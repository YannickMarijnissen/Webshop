using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace webshop.ViewModels
{
    public class EditProductViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
       
        public int Stock { get; set; }

       
        public IFormFile? ImageUrl { get; set; }
        public int CategoryId { get; set; } // maak dit int i.p.v. int?
        public IEnumerable<SelectListItem> Categories { get; set; } = new List<SelectListItem>();
    }
}
