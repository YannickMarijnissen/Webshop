namespace webshop.ViewModels
{
    public class OrderDetailsViewModel
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string ShippingAddress { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public List<string> ProductNames { get; set; } = new List<string>();
        public decimal Total { get; set; }
    }
}
