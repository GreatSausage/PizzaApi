namespace PizzaStoreApi.DTOs.Pizza
{
    public class PizzaUpdateDto
    {
        public string Name { get; set; } = string.Empty;
        public List<int> ToppingIds { get; set; } = new List<int>();
    }
}
