using Mozo.Entity;
using Mozo.Entity.Maestro;
using Mozo.Entity.Soporte;
using System.Collections.Generic;
namespace Mozo.DaSoporte.Interface.UnitOfWork
{
    public interface IUnitOfWorkSoporte : IUnitOfWork
    {
        //int Insert(SoporteEntity c);
        int Insert(SoporteEntity c);
        int Update(SoporteEntity c);
        int Delete(SoporteEntity c);
        int CloseEmail(SoporteEntity c);
        IEnumerable<SoporteEntity> GetAllOpen(SoporteEntity c);
        IEnumerable<SoporteEntity> GetAll(SoporteEntity c);
        SoporteEntity GetByIdEmail(SoporteEntity c);
        SoporteEntity GetById(SoporteEntity c);
        int UpdateArchivo(SoporteEntity c);
        ArchivoEntity GetByIdArchivo(SoporteEntity c);

    }
}