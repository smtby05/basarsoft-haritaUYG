/// Konum: Basar.Data/UnitOfWork.cs
namespace Basar.Data
{
    public class UnitOfWork : IUnitOfWork
    {
        // ... her şey aynı ...
        private readonly ApplicationDbContext _context;
        public IPointRepository Points { get; private set; }
        public IPolygonRepository Polygons { get; private set; }
        public ILineStringRepository LineStrings { get; private set; }
        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
            Points = new PointRepository(_context);
            Polygons = new PolygonRepository(_context);
            LineStrings = new LineStringRepository(_context);
        }

        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
            GC.SuppressFinalize(this); // Bu satırı ekle
        }
    }
}