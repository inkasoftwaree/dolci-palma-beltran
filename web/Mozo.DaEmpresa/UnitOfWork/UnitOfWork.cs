using Mozo.Comun.Data;
using Mozo.DaEmpresa.Interface.UnitOfWork;

namespace Mozo.DaEmpresa.UnitOfWork
{

    public partial class UnitOfWork : BaseUnitOfWork, IUnitOfWork
    {
        public UnitOfWork(IDbContext context) : base(context, true, "ext_empresa")
        {

        }

    }


}
