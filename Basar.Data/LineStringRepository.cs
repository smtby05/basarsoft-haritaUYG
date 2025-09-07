using Basar.Entity;

namespace Basar.Data
{
    public class LineStringRepository : Repository<LineString>, ILineStringRepository
    {
        public LineStringRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}