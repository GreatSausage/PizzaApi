using AutoMapper;
using PizzaStoreApi.DTOs.Topping;
using PizzaStoreApi.Interfaces;
using PizzaStoreApi.Models;

namespace PizzaStoreApi.Services
{
    public class ToppingService
    {
        private readonly IToppingRepository _repo;
        private readonly IMapper _mapper;

        public ToppingService(IToppingRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ToppingReadDto>> GetAllAsync()
        {
            var toppings = await _repo.GetAllAsync();
            return _mapper.Map<IEnumerable<ToppingReadDto>>(toppings);
        }

        public async Task<(bool Success, string Message, ToppingReadDto? Data)> CreateAsync(ToppingCreateDto dto)
        {
            if (await _repo.GetByNameAsync(dto.Name) != null)
                return (false, "Topping already exists.", null);

            var topping = _mapper.Map<Topping>(dto);
            await _repo.AddAsync(topping);
            await _repo.SaveChangesAsync();

            return (true, "Topping created successfully.", _mapper.Map<ToppingReadDto>(topping));
        }

        public async Task<(bool Success, string Message)> UpdateAsync(int id, ToppingUpdateDto dto)
        {
            var topping = await _repo.GetByIdAsync(id);
            if (topping == null)
                return (false, "Topping not found.");

            var existing = await _repo.GetByNameAsync(dto.Name);
            if (existing != null && existing.Id != id)
                return (false, "Topping name already exists.");

            topping.Name = dto.Name;
            _repo.Update(topping);
            await _repo.SaveChangesAsync();

            return (true, "Topping updated successfully.");
        }

        public async Task<(bool Success, string Message)> DeleteAsync(int id)
        {
            var topping = await _repo.GetByIdAsync(id);
            if (topping == null)
                return (false, "Topping not found.");

            _repo.Delete(topping);
            await _repo.SaveChangesAsync();

            return (true, "Topping deleted successfully.");
        }
    }
}
