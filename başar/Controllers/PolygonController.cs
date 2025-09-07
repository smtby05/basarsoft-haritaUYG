using basar.DTOs;
using basar.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace basar.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PolygonController : ControllerBase
    {
        private readonly IPolygonService _polygonService;

        public PolygonController(IPolygonService polygonService)
        {
            _polygonService = polygonService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var response = await _polygonService.GetAllAsync();
            return new ObjectResult(response) { StatusCode = response.StatusCode };
        }

        [HttpPost]
        public async Task<IActionResult> Create(PolygonDto dto)
        {
            var response = await _polygonService.CreateAsync(dto);
            return new ObjectResult(response) { StatusCode = response.StatusCode };
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, PolygonDto dto) // DİKKAT: Burası PolygonDto olmalı
        {
            var response = await _polygonService.UpdateAsync(id, dto);
            return new ObjectResult(response) { StatusCode = response.StatusCode };
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _polygonService.DeleteAsync(id);
            if (!response.IsSuccess)
            {
                return new ObjectResult(response) { StatusCode = response.StatusCode };
            }
            return NoContent();
        }
    }
}