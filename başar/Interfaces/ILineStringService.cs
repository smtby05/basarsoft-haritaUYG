using basar.DTOs;
using basar; // veya basar.Wrappers; hangisini kullanıyorsan
using System.Collections.Generic;
using System.Threading.Tasks;

namespace basar.Interfaces
{
    public interface ILineStringService
    {
        Task<ApiResponse<List<LineStringDto>>> GetAllAsync();
        Task<ApiResponse<LineStringDto>> CreateAsync(LineStringDto dto);

        // HATA BURADAYDI, DÜZELTİLDİ:
        Task<ApiResponse<LineStringDto>> UpdateAsync(int id, LineStringDto dto);

        Task<ApiResponse<string>> DeleteAsync(int id);
    }
}