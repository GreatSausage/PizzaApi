using Microsoft.EntityFrameworkCore;
using PizzaStoreApi.Data;
using PizzaStoreApi.Interfaces;
using PizzaStoreApi.Models;

namespace PizzaStoreApi.Repositories
{
    public class ToppingRepository : IToppingRepository
    {
        private readonly AppDbContext _context;

        public ToppingRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Topping>> GetAllAsync()
        {
            return await _context.Toppings.ToListAsync();
        }

        public async Task<Topping?> GetByIdAsync(int id)
        {
            return await _context.Toppings.FindAsync(id);
        }

        public async Task<Topping?> GetByNameAsync(string name)
        {
            return await _context.Toppings.FirstOrDefaultAsync(t => t.Name.ToLower() == name.ToLower());
        }

        public async Task AddAsync(Topping topping)
        {
            await _context.Toppings.AddAsync(topping);
        }

        public void Update(Topping topping)
        {
            _context.Toppings.Update(topping);
        }

        public void Delete(Topping topping)
        {
            _context.Toppings.Remove(topping);
        }

        public async Task<bool> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
