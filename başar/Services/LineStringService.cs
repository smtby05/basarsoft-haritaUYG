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
    public class LineStringService : ILineStringService
    {
        private readonly IUnitOfWork _unitOfWork;
        public LineStringService(IUnitOfWork unitOfWork) { _unitOfWork = unitOfWork; }

        public async Task<ApiResponse<List<LineStringDto>>> GetAllAsync()
        {
            var lineStrings = await _unitOfWork.LineStrings.GetAllAsync();
            // Düzeltme: DTO'ya Id ve Name alanları eklendi.
            var dtos = lineStrings.Select(p => new LineStringDto { Id = p.Id, Name = p.Name, Wkt = p.Wkt }).ToList();
            return ApiResponse<List<LineStringDto>>.Success(dtos, 200);
        }

        public async Task<ApiResponse<LineStringDto>> CreateAsync(LineStringDto dto)
        {
            // Düzeltme: DTO'dan gelen Name alanı eklendi.
            var lineString = new LineString { Name = dto.Name, Wkt = dto.Wkt };
            await _unitOfWork.LineStrings.AddAsync(lineString);
            await _unitOfWork.CompleteAsync();

            // Düzeltme: Oluşturulan kaydın Id'sini DTO'ya ekleyip geri dönelim.
            dto.Id = lineString.Id;
            return ApiResponse<LineStringDto>.Create(dto, 201);
        }

        // Hata Buradaydı, Tamamen Düzeltildi:
        public async Task<ApiResponse<LineStringDto>> UpdateAsync(int id, LineStringDto dto)
        {
            var existingLine = await _unitOfWork.LineStrings.GetByIdAsync(id);
            if (existingLine == null)
            {
                return ApiResponse<LineStringDto>.Fail("Çizgi bulunamadı.", 404);
            }

            existingLine.Name = dto.Name;
            existingLine.Wkt = dto.Wkt;

            _unitOfWork.LineStrings.Update(existingLine);
            await _unitOfWork.CompleteAsync();

            return ApiResponse<LineStringDto>.Success(dto, 200, "Çizgi başarıyla güncellendi.");
        }

        public async Task<ApiResponse<string>> DeleteAsync(int id)
        {
            var lineToDelete = await _unitOfWork.LineStrings.GetByIdAsync(id);
            if (lineToDelete == null)
            {
                return ApiResponse<string>.Fail("Çizgi bulunamadı.", 404);
            }

            _unitOfWork.LineStrings.Remove(lineToDelete);
            await _unitOfWork.CompleteAsync();
            // Düzeltme: Uyarı vermemesi için null yerine string.Empty döndürüyoruz.
            return ApiResponse<string>.Success(string.Empty, 204, "Çizgi başarıyla silindi.");
        }
    }
}