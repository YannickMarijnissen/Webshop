using Microsoft.EntityFrameworkCore;
using webshop.Models;

namespace webshop.Data
{
    public class WebshopDbContext : DbContext
    {
        public WebshopDbContext(DbContextOptions<WebshopDbContext> options) : base(options)
        {
        }

        // Tabellen
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<NutritionFact> NutritionFacts { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<ShoppingCartItem> ShoppingCartItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Relatie: Category → Products (1:N)
            modelBuilder.Entity<Category>()
                .HasMany(c => c.Products)
                .WithOne(p => p.Category)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Cascade);

            // Relatie: Product → NutritionFacts (1:N)
            modelBuilder.Entity<Product>()
                .HasMany(p => p.NutritionFacts)
                .WithOne(nf => nf.Product)
                .HasForeignKey(nf => nf.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            // Relatie: Order → OrderItems (1:N)
            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Order)
                .WithMany(o => o.Items)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            // Optioneel: configureer Product in OrderItem als foreign key
            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Product)
                .WithMany()
                .HasForeignKey(oi => oi.ProductId)
                .OnDelete(DeleteBehavior.Restrict); // producten mogen niet automatisch verwijderd worden
        }
    }
}
