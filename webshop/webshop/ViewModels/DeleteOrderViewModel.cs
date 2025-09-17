namespace webshop.ViewModels
{
    public class DeleteOrderViewModel
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;  // Vervangt CustomerName
        public string ShippingAddress { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
