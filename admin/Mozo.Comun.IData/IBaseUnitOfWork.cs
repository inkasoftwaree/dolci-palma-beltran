using System.Data;
using System.Threading.Tasks;

namespace Mozo.Comun.IData
{
    public interface IBaseUnitOfWork
    {
        IContext Context
        {
            get;
            set;
        }

        void BeginTransaction(IsolationLevel isolationLevel = IsolationLevel.ReadCommitted);

        bool Commit();

        void Rollback();

        int Save();

        int Save(string jsonAuthN);

        Task<int> SaveAsync();

        Task<int> SaveAsync(string jsonAuthN);
    }
}
