namespace webshop.Models
{
    public class ShoppingCartItem
    {
        public int ProductId { get; set; } // Product Id
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string ImageUrl { get; set; }
    }
}
