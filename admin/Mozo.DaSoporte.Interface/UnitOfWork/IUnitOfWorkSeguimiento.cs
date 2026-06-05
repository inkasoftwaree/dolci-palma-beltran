using Mozo.Entity;
using Mozo.Entity.Soporte;
using System.Collections.Generic;
namespace Mozo.DaSoporte.Interface.UnitOfWork
{
    public interface IUnitOfWorkSeguimiento : IUnitOfWork
    {

        int Insert(SeguimientoEntity c);
        int Update(SeguimientoEntity c);

        int Delete(SeguimientoEntity c);
        IEnumerable<SeguimientoEntity> GetAll(SeguimientoEntity c);
        SeguimientoEntity GetById(SeguimientoEntity c);
        int UpdateArchivo(SeguimientoEntity c);
        ArchivoEntity GetByIdArchivo(SeguimientoEntity c);
        


    }
}