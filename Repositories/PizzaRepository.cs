using Microsoft.EntityFrameworkCore;
using PizzaStoreApi.Data;
using PizzaStoreApi.Interfaces;
using PizzaStoreApi.Models;

namespace PizzaStoreApi.Repositories
{
    public class PizzaRepository : IPizzaRepository
    {
        private readonly AppDbContext _context;

        public PizzaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Pizza>> GetAllAsync()
        {
            return await _context.Pizzas
                .Include(p => p.PizzaToppings)
                .ThenInclude(pt => pt.Topping)
                .ToListAsync();
        }

        public async Task<Pizza?> GetByIdAsync(int id)
        {
            return await _context.Pizzas
                .Include(p => p.PizzaToppings)
                .ThenInclude(pt => pt.Topping)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Pizza> AddAsync(Pizza pizza, List<int> toppingIds)
        {
            pizza.PizzaToppings = toppingIds.Select(id => new PizzaTopping { ToppingId = id }).ToList();
            _context.Pizzas.Add(pizza);
            await _context.SaveChangesAsync();
            return pizza;
        }

        public async Task<bool> UpdateAsync(Pizza pizza, List<int> toppingIds)
        {
            var existingPizza = await _context.Pizzas
                .Include(p => p.PizzaToppings)
                .FirstOrDefaultAsync(p => p.Id == pizza.Id);

            if (existingPizza == null) return false;

            existingPizza.Name = pizza.Name;

            existingPizza.PizzaToppings.Clear();
            foreach (var tid in toppingIds)
                existingPizza.PizzaToppings.Add(new PizzaTopping { PizzaId = existingPizza.Id, ToppingId = tid });

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var pizza = await _context.Pizzas.FindAsync(id);
            if (pizza == null) return false;

            _context.Pizzas.Remove(pizza);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsByNameAsync(string name, int? excludeId = null)
        {
            return await _context.Pizzas
                .AnyAsync(p => p.Name.ToLower() == name.ToLower() && (excludeId == null || p.Id != excludeId));
        }
    }
}
