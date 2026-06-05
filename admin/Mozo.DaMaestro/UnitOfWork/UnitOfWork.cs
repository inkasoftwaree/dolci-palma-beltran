using Mozo.Comun.Data;
using Mozo.DaMaestro.Interface.UnitOfWork;

namespace Mozo.DaMaestro.UnitOfWork
{

    public partial class UnitOfWork : BaseUnitOfWork, IUnitOfWork
    {
        public UnitOfWork(IDbContext context) : base(context, true, "Maestros")
        {

        }

    }


}
