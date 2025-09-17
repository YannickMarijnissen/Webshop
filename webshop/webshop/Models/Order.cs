namespace webshop.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public string ShippingAddress { get; set; } = string.Empty;
        public string Status { get; set; } = "Pending";
        // Toegevoegde property voor totaal
        public decimal Total => Items.Sum(i => i.SubTotal);
        public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
    }
}
