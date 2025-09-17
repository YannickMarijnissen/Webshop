namespace webshop.ViewModels
{
    public class ShoppingCartViewModel
    {
        public List<ShoppingCartItemViewModel> Items { get; set; } = new List<ShoppingCartItemViewModel>();
        public decimal TotalPrice => Items.Sum(i => i.SubTotal);
    }
}
