using System.ComponentModel.DataAnnotations;

namespace webshop.ViewModels
{
    public class DeleteCategoryViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Naam categorie")]
        public string Name { get; set; }
    }
}
