using basar.DTOs;
using basar; 
using System.Collections.Generic;
using System.Threading.Tasks;

namespace basar.Interfaces
{
    public interface IPointService
    {
        Task<ApiResponse<List<PointDto>>> GetAllAsync();
        Task<ApiResponse<PointDto>> GetByIdAsync(int id);
        Task<ApiResponse<PointDto>> CreateAsync(PointDto dto);
        Task<ApiResponse<PointDto>> UpdateAsync(int id, PointDto dto);
        Task<ApiResponse<string>> DeleteAsync(int id);
        Task<ApiResponse<List<PointDto>>> AddRangeAsync(List<PointDto> dtos);
    }
}