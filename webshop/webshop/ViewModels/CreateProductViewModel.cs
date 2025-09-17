using System.ComponentModel.DataAnnotations;

namespace webshop.ViewModels
{
    public class CreateProductViewModel
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        public string Description { get; set; }

        [Required]
        [Range(0.01, 9999.99)]
        public decimal Price { get; set; }
        [Required]
        public int Stock { get; set; }

        
        public IFormFile ImageUrl { get; set; }

        [Required]
        public int CategoryId { get; set; }
    }
}
