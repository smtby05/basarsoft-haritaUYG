using Basar.Entity;
namespace Basar.Data
{
    public class PointRepository : Repository<Point>, IPointRepository
    {
        public PointRepository(ApplicationDbContext context) : base(context)
        {
        }
        // Point'e özel metotların içi gelecekte buraya doldurulabilir.
    }
}