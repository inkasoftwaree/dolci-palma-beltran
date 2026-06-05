using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Infrastructure;
using System.Threading;
using System.Threading.Tasks;

namespace Mozo.Comun.Data
{
    public interface IDbContext
    {
        ChangeTracker ChangeTracker { get; }

        DatabaseFacade Database { get; }

        void Dispose();

        EntityEntry<T> Entry<T>(T entity) where T : class;

        void SaveAudit();

        int SaveChanges();

        void SaveChanges(string jsonAuthN);

        Task<int> SaveChangesAsync(CancellationToken cancellationToken);

        Task SaveChangesAsync(string jsonAuthN);

        DbSet<T> Set<T>() where T : class;
    }
}
