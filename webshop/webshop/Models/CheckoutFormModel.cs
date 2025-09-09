using System.ComponentModel.DataAnnotations;

namespace webshop.Models
{
    public class CheckoutFormModel
    {
        [Required]
        [Display(Name = "Volledige naam")]
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [Display(Name = "Adres")]
        public string Address { get; set; }

        [Required]
        [Display(Name = "Postcode")]
        public string PostalCode { get; set; }

        [Required]
        [Display(Name = "Stad")]
        public string City { get; set; }

        [Required]
        [CreditCard]
        [Display(Name = "Creditcardnummer")]
        public string CardNumber { get; set; }

        [Required]
        [Display(Name = "Vervaldatum")]
        public string Expiry { get; set; }

        [Required]
        [Display(Name = "CVC")]
        public string CVC { get; set; }
    }
}
