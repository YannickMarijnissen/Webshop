namespace webshop.Models
{
    public class OrderItem
    {
        public int Id { get; set; }   // Primary Key (EF vereist dit)

        // Foreign keys
        public int OrderId { get; set; }
        public Order Order { get; set; }

       
        public int ProductId { get; set; }
        public Product Product { get; set; }

        // Product info
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }

        public decimal SubTotal => Price * Quantity;
    }
}
