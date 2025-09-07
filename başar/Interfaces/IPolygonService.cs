using basar.DTOs;
using basar; // veya basar.Wrappers; hangisini kullanıyorsan
using System.Collections.Generic;
using System.Threading.Tasks;

namespace basar.Interfaces
{
    public interface IPolygonService
    {
        Task<ApiResponse<List<PolygonDto>>> GetAllAsync();
        Task<ApiResponse<PolygonDto>> CreateAsync(PolygonDto dto);

        // HATA BURADAYDI, DÜZELTİLDİ:
        Task<ApiResponse<PolygonDto>> UpdateAsync(int id, PolygonDto dto);

        Task<ApiResponse<string>> DeleteAsync(int id);
    }
}