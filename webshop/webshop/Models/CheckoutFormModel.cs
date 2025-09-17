using System.ComponentModel.DataAnnotations;

namespace webshop.Models
{

    public class CheckoutFormModel
    {
        [Display(Name = "Volledige naam")]
        public string? FullName { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        [Display(Name = "Adres")]
        public string? Address { get; set; }

        [Display(Name = "Postcode")]
        public string? PostalCode { get; set; }

        [Display(Name = "Stad")]
        public string? City { get; set; }

        [CreditCard]
        [Display(Name = "Creditcardnummer")]
        public string? CardNumber { get; set; }

        [Display(Name = "Vervaldatum")]
        public string? Expiry { get; set; }

        [Display(Name = "CVC")]
        public string? CVC { get; set; }
    }

}
