using System.ComponentModel.DataAnnotations;

namespace webshop.ViewModels
{
    public class EditCategoryViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Naam is verplicht")]
        [StringLength(50, ErrorMessage = "Naam mag maximaal 50 tekens zijn")]
        [Display(Name = "Naam categorie")]
        public string Name { get; set; }
    }
}
