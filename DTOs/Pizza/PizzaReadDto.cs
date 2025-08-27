namespace PizzaStoreApi.DTOs.Pizza
{
    public class PizzaReadDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<string> Toppings { get; set; } = new List<string>();
    }
}
