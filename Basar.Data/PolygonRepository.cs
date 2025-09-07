using Basar.Entity;
namespace Basar.Data
{
    public class PolygonRepository : Repository<Polygon>, IPolygonRepository
    {
        public PolygonRepository(ApplicationDbContext context) : base(context) { }
    }
}