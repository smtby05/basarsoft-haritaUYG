// Konum: Basar.Data/IUnitOfWork.cs
using System;
using System.Threading.Tasks;

namespace Basar.Data
{
    public interface IUnitOfWork : IDisposable
    {
        IPointRepository Points { get; } // Her repository için bir property
                                         // IUserRepository Users { get; } // Gelecekte eklenecekler...
        IPolygonRepository Polygons { get; }
        ILineStringRepository LineStrings { get; }
        Task<int> CompleteAsync(); // SaveChanges işlemini yapacak metot
    }
}