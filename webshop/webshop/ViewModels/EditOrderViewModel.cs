using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace webshop.ViewModels
{
    public class EditOrderViewModel
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string ShippingAddress { get; set; } = string.Empty;

        [Required]
        public DateTime OrderDate { get; set; } = DateTime.Now;

        [Required]
        public string Status { get; set; } = "Pending";

        public List<int> ProductIds { get; set; } = new List<int>();
        public List<SelectListItem> Products { get; set; } = new List<SelectListItem>();

        // Toegevoegd: dropdown-opties voor status
        public List<SelectListItem> StatusOptions { get; set; } = new List<SelectListItem>
        {
            new SelectListItem { Value = "Pending", Text = "Pending" },
            new SelectListItem { Value = "Delivered", Text = "Delivered" },
            new SelectListItem { Value = "Cancelled", Text = "Cancelled" }
        };
    }
}
