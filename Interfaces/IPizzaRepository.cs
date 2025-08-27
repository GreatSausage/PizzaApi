using PizzaStoreApi.Models;

namespace PizzaStoreApi.Interfaces
{
    public interface IPizzaRepository
    {
        Task<IEnumerable<Pizza>> GetAllAsync();
        Task<Pizza?> GetByIdAsync(int id);
        Task<Pizza> AddAsync(Pizza pizza, List<int> toppingIds);
        Task<bool> UpdateAsync(Pizza pizza, List<int> toppingIds);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsByNameAsync(string name, int? excludeId = null);
    }
}
