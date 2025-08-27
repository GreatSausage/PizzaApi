using PizzaStoreApi.Models;

namespace PizzaStoreApi.Interfaces
{
    public interface IToppingRepository
    {
        Task<IEnumerable<Topping>> GetAllAsync();
        Task<Topping?> GetByIdAsync(int id);
        Task<Topping?> GetByNameAsync(string name);
        Task AddAsync(Topping topping);
        void Update(Topping topping);
        void Delete(Topping topping);
        Task<bool> SaveChangesAsync();
    }
}
