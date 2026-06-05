using Mozo.Entity.Soporte;
using System.Collections.Generic;
namespace Mozo.DaSoporte.Interface.UnitOfWork
{
    public interface IUnitOfWorkReporte : IUnitOfWork
    {
        IEnumerable<SoporteEntity> GetAllXls(SoporteEntity c);
    }
}