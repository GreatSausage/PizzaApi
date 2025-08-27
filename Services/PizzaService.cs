using AutoMapper;
using PizzaStoreApi.DTOs.Pizza;
using PizzaStoreApi.Interfaces;
using PizzaStoreApi.Models;

namespace PizzaStoreApi.Services
{
    public class PizzaService
    {
        private readonly IPizzaRepository _pizzaRepository;
        private readonly IToppingRepository _toppingRepository;
        private readonly IMapper _mapper;

        public PizzaService(IPizzaRepository pizzaRepository, IToppingRepository toppingRepository, IMapper mapper)
        {
            _pizzaRepository = pizzaRepository;
            _toppingRepository = toppingRepository;
            _mapper = mapper;
        }

        public async Task<(bool Success, string Message, PizzaReadDto? Data)> CreateAsync(PizzaCreateDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                return (false, "Pizza name cannot be empty.", null);

            if (await _pizzaRepository.ExistsByNameAsync(dto.Name))
                return (false, "Pizza name already exists.", null);

            // Validate toppings exist
            var validToppingIds = (await _toppingRepository.GetAllAsync()).Select(t => t.Id).ToHashSet();
            if (!dto.ToppingIds.All(id => validToppingIds.Contains(id)))
                return (false, "One or more toppings do not exist.", null);

            var pizza = _mapper.Map<Pizza>(dto);
            var savedPizza = await _pizzaRepository.AddAsync(pizza, dto.ToppingIds);
            var readDto = _mapper.Map<PizzaReadDto>(savedPizza);

            return (true, "Pizza created successfully.", readDto);
        }

        public async Task<IEnumerable<PizzaReadDto>> GetAllAsync()
        {
            var pizzas = await _pizzaRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<PizzaReadDto>>(pizzas);
        }

        public async Task<PizzaReadDto?> GetByIdAsync(int id)
        {
            var pizza = await _pizzaRepository.GetByIdAsync(id);
            return pizza == null ? null : _mapper.Map<PizzaReadDto>(pizza);
        }

        public async Task<(bool Success, string Message)> UpdateAsync(int id, PizzaUpdateDto dto)
        {
            var existing = await _pizzaRepository.GetByIdAsync(id);
            if (existing == null) return (false, "Pizza not found.");

            if (string.IsNullOrWhiteSpace(dto.Name))
                return (false, "Pizza name cannot be empty.");

            if (await _pizzaRepository.ExistsByNameAsync(dto.Name, id))
                return (false, "Another pizza with this name already exists.");

            var validToppingIds = (await _toppingRepository.GetAllAsync()).Select(t => t.Id).ToHashSet();
            if (!dto.ToppingIds.All(id => validToppingIds.Contains(id)))
                return (false, "One or more toppings do not exist.");

            var pizza = _mapper.Map<Pizza>(dto);
            pizza.Id = id;

            var success = await _pizzaRepository.UpdateAsync(pizza, dto.ToppingIds);
            return success ? (true, "Pizza updated successfully.") : (false, "Failed to update pizza.");
        }

        public async Task<(bool Success, string Message)> DeleteAsync(int id)
        {
            var success = await _pizzaRepository.DeleteAsync(id);
            return success ? (true, "Pizza deleted successfully.") : (false, "Pizza not found.");
        }
    }
}
