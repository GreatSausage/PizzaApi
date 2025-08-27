using Microsoft.AspNetCore.Mvc;
using PizzaStoreApi.DTOs.Topping;
using PizzaStoreApi.Services;

namespace PizzaStoreApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ToppingsController : ControllerBase
    {
        private readonly ToppingService _service;

        public ToppingsController(ToppingService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var toppings = await _service.GetAllAsync();
            return Ok(toppings);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ToppingCreateDto dto)
        {
            var result = await _service.CreateAsync(dto);
            if (!result.Success) return BadRequest(result.Message);

            return CreatedAtAction(nameof(GetAll), new { id = result.Data?.Id }, result.Data);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ToppingUpdateDto dto)
        {
            var result = await _service.UpdateAsync(id, dto);
            if (!result.Success) return BadRequest(result.Message);

            return Ok(result.Message);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.DeleteAsync(id);
            if (!result.Success) return NotFound(result.Message);

            return Ok(result.Message);
        }
    }
}
