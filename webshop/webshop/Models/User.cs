using Microsoft.AspNetCore.Identity;

namespace webshop.Models
{
    public class User : IdentityUser
    {
        public string? Naam { get; set; }
        public string? Voornaam { get; set; }
        public string? Straat { get; set; }
        public string? Gemeente { get; set; }
        public int? Huisnummer { get; set; }
        public int? Postcode { get; set; }
    }
}
