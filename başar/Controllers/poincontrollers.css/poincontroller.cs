using basar.DTOs;
using basar.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace basar.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PointController : ControllerBase
    {
        private readonly IPointService _pointService;
        public PointController(IPointService pointService) { _pointService = pointService; }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var response = await _pointService.GetAllAsync();
            return new ObjectResult(response) { StatusCode = response.StatusCode };
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var response = await _pointService.GetByIdAsync(id);
            return new ObjectResult(response) { StatusCode = response.StatusCode };
        }

        [HttpPost]
        public async Task<IActionResult> Create(PointDto dto)
        {
            var response = await _pointService.CreateAsync(dto);
            return new ObjectResult(response) { StatusCode = response.StatusCode };
        }

        [HttpPut("{id}")] // SADECE BİR TANE OLMALI
        public async Task<IActionResult> Update(int id, PointDto dto)
        {
            var response = await _pointService.UpdateAsync(id, dto);
            return new ObjectResult(response) { StatusCode = response.StatusCode };
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _pointService.DeleteAsync(id);
            if (!response.IsSuccess)
            {
                return new ObjectResult(response) { StatusCode = response.StatusCode };
            }
            return NoContent();
        }
    }
}