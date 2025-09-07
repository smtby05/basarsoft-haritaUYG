using Basar.Data;
using basar.DTOs;
using Basar.Entity;
using basar.Interfaces;
using basar; // ApiResponse için
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace basar.Services
{
    public class PolygonService : IPolygonService
    {
        private readonly IUnitOfWork _unitOfWork;
        public PolygonService(IUnitOfWork unitOfWork) { _unitOfWork = unitOfWork; }

        public async Task<ApiResponse<List<PolygonDto>>> GetAllAsync()
        {
            var polygons = await _unitOfWork.Polygons.GetAllAsync();
            var dtos = polygons.Select(p => new PolygonDto { Id = p.Id, Name = p.Name, Wkt = p.Wkt }).ToList();
            return ApiResponse<List<PolygonDto>>.Success(dtos, 200);
        }

        public async Task<ApiResponse<PolygonDto>> CreateAsync(PolygonDto dto)
        {
            var polygon = new Polygon { Name = dto.Name, Wkt = dto.Wkt };
            await _unitOfWork.Polygons.AddAsync(polygon);
            await _unitOfWork.CompleteAsync();

            dto.Id = polygon.Id;
            return ApiResponse<PolygonDto>.Create(dto, 201);
        }
        
        // Hata Buradaydı, Tamamen Düzeltildi:
        public async Task<ApiResponse<PolygonDto>> UpdateAsync(int id, PolygonDto dto)
        {
            var existingPolygon = await _unitOfWork.Polygons.GetByIdAsync(id);
            if (existingPolygon == null)
            {
                return ApiResponse<PolygonDto>.Fail("Poligon bulunamadı.", 404);
            }

            existingPolygon.Name = dto.Name;
            existingPolygon.Wkt = dto.Wkt;

            _unitOfWork.Polygons.Update(existingPolygon);
            await _unitOfWork.CompleteAsync();

            return ApiResponse<PolygonDto>.Success(dto, 200, "Poligon başarıyla güncellendi.");
        }

        public async Task<ApiResponse<string>> DeleteAsync(int id)
        {
            var polygonToDelete = await _unitOfWork.Polygons.GetByIdAsync(id);
            if (polygonToDelete == null)
            {
                return ApiResponse<string>.Fail("Poligon bulunamadı.", 404);
            }

            _unitOfWork.Polygons.Remove(polygonToDelete);
            await _unitOfWork.CompleteAsync();
            return ApiResponse<string>.Success(string.Empty, 204, "Poligon başarıyla silindi.");
        }
    }
}