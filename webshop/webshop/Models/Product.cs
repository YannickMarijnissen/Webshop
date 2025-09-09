namespace webshop.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string ImageUrl { get; set; }
        public double Rating { get; set; }

        // Relatie met NutritionFacts
        public ICollection<NutritionFact> NutritionFacts { get; set; } = new List<NutritionFact>();

        // Relatie met Category
        public int? CategoryId { get; set; } // nullable als product nog geen categorie heeft
        public Category Category { get; set; }
    }
}
