using System.ComponentModel.DataAnnotations;

namespace webshop.ViewModels
{
    public class CreateCategoryViewModel
    {
        [Required(ErrorMessage = "Naam is verplicht")]
        [StringLength(50, ErrorMessage = "Naam mag maximaal 50 tekens zijn")]
        public string Name { get; set; }
    }
}
