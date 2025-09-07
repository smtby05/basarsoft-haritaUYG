// Konum: Basar.Data/IRepository.cs
namespace Basar.Data
{
    public interface IRepository<T> where T : class
    {
        Task<T?> GetByIdAsync(int id); // Soru işareti (?) eklendi
        // ... diğer metotlar aynı ...
        Task<IEnumerable<T>> GetAllAsync();
        Task AddAsync(T entity);
        Task AddRangeAsync(IEnumerable<T> entities);
        void Remove(T entity);
        void RemoveRange(IEnumerable<T> entities);
        void Update(T entity);
    }
}