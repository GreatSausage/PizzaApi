using Microsoft.AspNetCore.Mvc;
using PizzaStoreApi.DTOs.Pizza;
using PizzaStoreApi.Services;

namespace PizzaStoreApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PizzaController : ControllerBase
    {
        private readonly PizzaService _pizzaService;

        public PizzaController(PizzaService pizzaService)
        {
            _pizzaService = pizzaService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var pizzas = await _pizzaService.GetAllAsync();
            return Ok(pizzas);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var pizza = await _pizzaService.GetByIdAsync(id);
            if (pizza == null) return NotFound(new { Message = "Pizza not found." });
            return Ok(pizza);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] PizzaCreateDto dto)
        {
            var result = await _pizzaService.CreateAsync(dto);
            if (!result.Success) return BadRequest(new { Message = result.Message });
            return CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, result.Data);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] PizzaUpdateDto dto)
        {
            var result = await _pizzaService.UpdateAsync(id, dto);
            if (!result.Success) return BadRequest(new { Message = result.Message });
            return Ok(new { Message = result.Message });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _pizzaService.DeleteAsync(id);
            if (!result.Success) return NotFound(new { Message = result.Message });
            return Ok(new { Message = result.Message });
        }
    }
}
