using Mozo.DaEmpresa.Interface.Entity;
using System.Collections.Generic;
namespace Mozo.DaEmpresa.Interface.UnitOfWork
{
    public partial interface IUnitOfWorkTelCor : IUnitOfWork
    {
        IEnumerable<TelCorEntity> GetAll(TelCorEntity c);
    }

}
