using Mozo.Comun.Data;
using Mozo.DaBoga.Interface.UnitOfWork;

namespace Mozo.DaBoga.UnitOfWork
{

    public partial class UnitOfWork : BaseUnitOfWork, IUnitOfWork
    {
        public UnitOfWork(IDbContext context) : base(context, true, "Boga")
        {

        }

    }


}
