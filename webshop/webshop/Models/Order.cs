    namespace webshop.Models
    {
        public class Order
        {
            public int Id { get; set; }
            public string UserId { get; set; }
            public DateTime OrderDate { get; set; }

            public List<OrderItem> Items { get; set; } = new List<OrderItem>();

        public string ShippingAddress { get; set; }
        public string Status { get; set; } = "Pending";
        public decimal Total => Items.Sum(i => i.SubTotal);
        }
    }
