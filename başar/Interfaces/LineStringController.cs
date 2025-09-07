using basar.DTOs;
using basar.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace basar.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LineStringController : ControllerBase
    {
        private readonly ILineStringService _lineStringService;
        public LineStringController(ILineStringService lineStringService) { _lineStringService = lineStringService; }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var response = await _lineStringService.GetAllAsync();
            return new ObjectResult(response) { StatusCode = response.StatusCode };
        }

        [HttpPost]
        public async Task<IActionResult> Create(LineStringDto dto) // DİKKAT: Burası LineStringDto olmalı
        {
            var response = await _lineStringService.CreateAsync(dto);
            return new ObjectResult(response) { StatusCode = response.StatusCode };
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, LineStringDto dto) // DİKKAT: Burası LineStringDto olmalı
        {
            var response = await _lineStringService.UpdateAsync(id, dto);
            return new ObjectResult(response) { StatusCode = response.StatusCode };
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _lineStringService.DeleteAsync(id);
            if (!response.IsSuccess)
            {
                return new ObjectResult(response) { StatusCode = response.StatusCode };
            }
            return NoContent();
        }
    }
}