using Mozo.Entity;
using Mozo.Entity.Maestro;
using System.Collections.Generic;
namespace Mozo.DaMaestro.Interface.UnitOfWork
{
    public partial interface IUnitOfWorkEmpresa : IUnitOfWork
    {
        int Insert(EmpresaEntity c);
        int Update(EmpresaEntity c);
        int UpdateState(EmpresaEntity c);
        int Delete(EmpresaEntity c);
        EmpresaEntity GetById(EmpresaEntity c);
        IEnumerable<EmpresaEntity> GetAll(EmpresaEntity c);
        IEnumerable<EmpresaEntity> GetAllActivo(EmpresaEntity c);


        int UpdateArchivo(EmpresaEntity c);
        ArchivoEntity GetByIdArchivo(EmpresaEntity c);


    }
}
