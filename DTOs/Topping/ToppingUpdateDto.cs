using System.ComponentModel.DataAnnotations;

namespace PizzaStoreApi.DTOs.Topping
{
    public class ToppingUpdateDto
    {
        [Required(ErrorMessage = "Topping name is required.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Topping name must be between 2 and 50 characters.")]
        public string Name { get; set; } = string.Empty;
    }
}
