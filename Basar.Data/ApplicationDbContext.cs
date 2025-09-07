using Microsoft.EntityFrameworkCore;
using Basar.Entity;

namespace Basar.Data; 

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Point> Points 
    
    { get; set; }
    public DbSet<LineString> LineStrings { get; set; }
    public DbSet<Polygon> Polygons { get; set; }
}