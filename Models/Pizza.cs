namespace PizzaStoreApi.Models
{
    public class Pizza
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public ICollection<PizzaTopping> PizzaToppings { get; set; } = new List<PizzaTopping>();
    }

    public class PizzaTopping
    {
        public int PizzaId { get; set; }
        public Pizza Pizza { get; set; } = null!;

        public int ToppingId { get; set; }
        public Topping Topping { get; set; } = null!;
    }
}
