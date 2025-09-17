namespace webshop.ViewModels
{
    public class ShoppingCartItemViewModel
    {
        public int ProductId { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public decimal SubTotal => Price * Quantity;
    }
}
