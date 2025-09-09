namespace webshop.Models
{
    public class NutritionFact
    {
        public int Id { get; set; }

        // Relatie naar product
        public int ProductId { get; set; }
        public Product Product { get; set; }

        // Dynamische key-value opslag
        public string Name { get; set; }   // bv. "Caffeine", "Calories", "Protein"
        public string Value { get; set; }  // bv. "200mg", "120 kcal", "24g"
    }
}
