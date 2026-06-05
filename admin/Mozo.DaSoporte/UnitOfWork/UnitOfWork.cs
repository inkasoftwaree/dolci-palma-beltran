using Mozo.Comun.Data;
using Mozo.DaSoporte.Interface.UnitOfWork;

namespace Mozo.DaSoporte.UnitOfWork
{
    public partial class UnitOfWork : BaseUnitOfWork, IUnitOfWork
    {
        public UnitOfWork(IDbContext context) : base(context, true, "Soporte")
        {

        }
    }


}
