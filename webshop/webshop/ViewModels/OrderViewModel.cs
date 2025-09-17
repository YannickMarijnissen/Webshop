namespace webshop.ViewModels
{
    public class OrderViewModel
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }
        public List<OrderItemViewModel> Items { get; set; }
        public decimal Total => Items.Sum(i => i.SubTotal);
    }
}
