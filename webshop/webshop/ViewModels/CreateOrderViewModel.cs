using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace webshop.ViewModels
{
    public class CreateOrderViewModel
    {
        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        public string ShippingAddress { get; set; } = string.Empty;

        [Required]
        public DateTime OrderDate { get; set; } = DateTime.Now;

        [Required]
        public string Status { get; set; } = "Pending";

        public List<int> ProductIds { get; set; } = new List<int>();

        public List<SelectListItem> Products { get; set; } = new List<SelectListItem>();

        public List<SelectListItem> StatusOptions { get; set; } = new List<SelectListItem>
        {
            new SelectListItem { Value = "Pending", Text = "Pending" },
            new SelectListItem { Value = "Delivered", Text = "Delivered" },
            new SelectListItem { Value = "Cancelled", Text = "Cancelled" }
        };
    }
}
