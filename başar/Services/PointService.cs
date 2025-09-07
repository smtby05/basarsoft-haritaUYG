using Basar.Data;
using basar.DTOs;
using Basar.Entity;
using basar.Interfaces;
using basar.Resources;
using basar; // 'using basar.Wrappers;' satırını sildik
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace basar.Services
{
    public class PointService : IPointService
    {
        private readonly IUnitOfWork _unitOfWork;
        public PointService(IUnitOfWork unitOfWork) { _unitOfWork = unitOfWork; }

        public async Task<ApiResponse<PointDto>> CreateAsync(PointDto dto)
        {
            var validationError = ValidateDto(dto);
            if (validationError != null) return ApiResponse<PointDto>.Fail(validationError, 400);

            var newPoint = new Point { Name = dto.Name, Wkt = dto.Wkt };
            await _unitOfWork.Points.AddAsync(newPoint);
            await _unitOfWork.CompleteAsync();

            var createdDto = new PointDto { Id = newPoint.Id, Name = newPoint.Name, Wkt = newPoint.Wkt };
            return ApiResponse<PointDto>.Create(createdDto, 201, Messages.DataCreateSuccess);
        }

        public async Task<ApiResponse<List<PointDto>>> GetAllAsync()
        {
            var points = await _unitOfWork.Points.GetAllAsync();
            var pointDtos = points.Select(p => new PointDto { Id = p.Id, Name = p.Name, Wkt = p.Wkt }).ToList();
            return ApiResponse<List<PointDto>>.Success(pointDtos, 200, Messages.DataGetSuccess);
        }

        public async Task<ApiResponse<PointDto>> GetByIdAsync(int id)
        {
            var point = await _unitOfWork.Points.GetByIdAsync(id);
            if (point == null) return ApiResponse<PointDto>.Fail(Messages.DataNotFound, 404);

            var pointDto = new PointDto { Id = point.Id, Name = point.Name, Wkt = point.Wkt };
            return ApiResponse<PointDto>.Success(pointDto, 200);
        }

        public async Task<ApiResponse<PointDto>> UpdateAsync(int id, PointDto dto)
        {
            var existingPoint = await _unitOfWork.Points.GetByIdAsync(id);
            if (existingPoint == null) return ApiResponse<PointDto>.Fail(Messages.DataNotFound, 404);

            existingPoint.Name = dto.Name;
            existingPoint.Wkt = dto.Wkt;
            _unitOfWork.Points.Update(existingPoint);
            await _unitOfWork.CompleteAsync();
            return ApiResponse<PointDto>.Success(dto, 200, Messages.DataUpdateSuccess);
        }

        public async Task<ApiResponse<string>> DeleteAsync(int id)
        {
            var pointToDelete = await _unitOfWork.Points.GetByIdAsync(id);
            if (pointToDelete == null) return ApiResponse<string>.Fail(Messages.DataNotFound, 404);

            _unitOfWork.Points.Remove(pointToDelete);
            await _unitOfWork.CompleteAsync();
            return ApiResponse<string>.Success(string.Empty, 204, Messages.DataDeleteSuccess);
        }

        public async Task<ApiResponse<List<PointDto>>> AddRangeAsync(List<PointDto> dtos)
        {
            if (dtos == null || !dtos.Any()) return ApiResponse<List<PointDto>>.Fail(Messages.BodyEmpty, 400);

            var pointsToAdd = new List<Point>();
            foreach (var dto in dtos)
            {
                var validationError = ValidateDto(dto);
                if (validationError != null) return ApiResponse<List<PointDto>>.Fail($"'{dto.Name}' isimli noktada hata: {validationError}", 400);
                pointsToAdd.Add(new Point { Name = dto.Name, Wkt = dto.Wkt });
            }

            await _unitOfWork.Points.AddRangeAsync(pointsToAdd);
            await _unitOfWork.CompleteAsync();
            return ApiResponse<List<PointDto>>.Create(dtos, 201, $"{dtos.Count} adet kayıt başarıyla eklendi.");
        }

        private string? ValidateDto(PointDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name)) return Messages.NameRequired;
            var wktRegex = new Regex(@"^POINT\(\s*-?\d+(\.\d+)?\s+-?\d+(\.\d+)?\s*\)$");
            if (string.IsNullOrWhiteSpace(dto.Wkt) || !wktRegex.IsMatch(dto.Wkt))
            {
                return Messages.WktInvalidFormat;
            }
            return null;
        }
    }
}